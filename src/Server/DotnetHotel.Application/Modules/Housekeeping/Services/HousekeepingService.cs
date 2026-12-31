using DotnetHotel.Application.Common;
using DotnetHotel.Domain.Modules.Employees;
using DotnetHotel.Domain.Modules.Housekeeping;
using DotnetHotel.Domain.Modules.Reservations;
using DotnetHotel.Domain.Modules.Rooms;

namespace DotnetHotel.Application.Modules.Housekeeping.Services;

public sealed class HousekeepingService(
    IHousekeepingRepository repository,
    IUnitOfWork unitOfWork,
    IHousekeepingPushSender pushSender) : IHousekeepingService
{
    public async Task<IReadOnlyList<HousekeepingTaskDto>> ListTasksAsync(string userId, bool isManager, CancellationToken cancellationToken)
        => (await repository.ListTasksAsync(userId, isManager, cancellationToken)).Select(ToDto).ToArray();

    public async Task<IReadOnlyList<HousekeepingCleanerDto>> ListCleanersAsync(CancellationToken cancellationToken)
        => (await repository.ListEligibleCleanersAsync(cancellationToken))
            .Select(item => new HousekeepingCleanerDto(item.Id, item.Name, item.Email))
            .ToArray();

    public Task<IReadOnlySet<Guid>> ListRoomsWithOpenCheckoutTasksAsync(CancellationToken cancellationToken)
        => repository.ListRoomsWithOpenCheckoutTasksAsync(cancellationToken);

    public async Task<HousekeepingTaskDto> CreateCustomTaskAsync(CreateHousekeepingTaskRequest request, string createdByUserId, CancellationToken cancellationToken)
    {
        if (request.RoomId.HasValue && await repository.FindRoomAsync(request.RoomId.Value, cancellationToken) is null)
        {
            throw new ResourceNotFoundException("Room", request.RoomId.Value);
        }

        var cleaners = await repository.ListEligibleCleanersAsync(cancellationToken);
        Employee? assignedEmployee;
        var assignedByRoundRobin = false;
        if (request.AssignedEmployeeId.HasValue)
        {
            assignedEmployee = cleaners.SingleOrDefault(item => item.Id == request.AssignedEmployeeId.Value)
                ?? throw new InvalidOperationException("The selected Room Cleaner is not active or does not have a linked account.");
        }
        else
        {
            assignedEmployee = await ChooseNextCleanerAsync(cleaners, cancellationToken);
            assignedByRoundRobin = assignedEmployee is not null;
        }

        var task = new HousekeepingTask(
            HousekeepingTaskType.Custom,
            request.Description,
            request.RoomId,
            null,
            assignedEmployee?.Id,
            assignedByRoundRobin,
            createdByUserId);
        repository.AddTask(task);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        var loaded = await repository.FindTaskByIdAsync(task.Id, cancellationToken) ?? task;
        return ToDto(loaded);
    }

    public async Task<HousekeepingTaskDto> SetStatusAsync(Guid id, HousekeepingTaskStatus status, string userId, bool isManager, CancellationToken cancellationToken)
    {
        var task = await FindTaskAsync(id, cancellationToken);
        if (!isManager && task.AssignedEmployee?.IdentityUserId != userId)
        {
            throw new ForbiddenAccessException();
        }

        if (!isManager && status == HousekeepingTaskStatus.Pending)
        {
            throw new InvalidOperationException("Cleaners can move tasks to InProgress or Done.");
        }

        if (task.Status == HousekeepingTaskStatus.Done && status != HousekeepingTaskStatus.Done)
        {
            throw new InvalidOperationException("Completed tasks can only be reopened by Reception or Admin.");
        }

        task.SetStatus(status);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(task);
    }

    public async Task<HousekeepingTaskDto> AssignAsync(Guid id, Guid? employeeId, CancellationToken cancellationToken)
    {
        var task = await FindTaskAsync(id, cancellationToken);
        var assignmentChanged = task.AssignedEmployeeId != employeeId;
        Employee? assignedEmployee = null;
        if (employeeId.HasValue)
        {
            assignedEmployee = await repository.FindEligibleCleanerAsync(employeeId.Value, cancellationToken)
                ?? throw new InvalidOperationException("The selected Room Cleaner is not active or does not have a linked account.");
        }

        task.Assign(employeeId);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        if (assignmentChanged && task.IsUrgent && task.Status != HousekeepingTaskStatus.Done)
        {
            await SendUrgentTaskNotificationAsync(task, assignedEmployee?.IdentityUserId, cancellationToken);
        }

        return ToDto(await repository.FindTaskByIdAsync(id, cancellationToken) ?? task);
    }

    public async Task<HousekeepingTaskDto> ReopenAsync(Guid id, CancellationToken cancellationToken)
    {
        var task = await FindTaskAsync(id, cancellationToken);
        task.Reopen();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        if (task.IsUrgent)
        {
            await SendUrgentTaskNotificationAsync(task, task.AssignedEmployee?.IdentityUserId, cancellationToken);
        }

        return ToDto(task);
    }

    public async Task CreateCheckoutTasksAsync(Reservation reservation, CancellationToken cancellationToken)
    {
        var cleaners = await repository.ListEligibleCleanersAsync(cancellationToken);
        var lastAssignedEmployeeId = cleaners.Count > 0
            ? await repository.GetLastRoundRobinEmployeeIdAsync(cancellationToken)
            : null;

        foreach (var reservationRoom in reservation.Rooms)
        {
            if (reservationRoom.Room is { HousekeepingStatus: not HousekeepingStatus.Maintenance } room)
            {
                room.ChangeStatus(HousekeepingStatus.Available);
            }

            if (await repository.CheckoutTaskExistsAsync(reservation.Id, reservationRoom.RoomId, cancellationToken)) continue;

            var assignee = ChooseNextCleaner(cleaners, lastAssignedEmployeeId);
            var roomNumber = reservationRoom.Room?.RoomNumber ?? "Room";
            var task = new HousekeepingTask(
                HousekeepingTaskType.CheckoutCleaning,
                $"Clean room {roomNumber} after checkout.",
                reservationRoom.RoomId,
                reservation.Id,
                assignee?.Id,
                assignee is not null);
            repository.AddTask(task);
            if (assignee is not null) lastAssignedEmployeeId = assignee.Id;
        }
    }

    public async Task<IReadOnlyList<HousekeepingUrgentNotification>> MarkRoomsUrgentAsync(IReadOnlyCollection<Guid> roomIds, CancellationToken cancellationToken)
    {
        var tasks = await repository.ListOpenCheckoutTasksByRoomIdsAsync(roomIds, cancellationToken);
        var notifications = new List<HousekeepingUrgentNotification>();
        string[]? managerIds = null;
        foreach (var task in tasks)
        {
            if (!task.MarkUrgent()) continue;
            var roomNumber = task.Room?.RoomNumber ?? "Room";
            var recipientIds = task.AssignedEmployee?.IdentityUserId is { Length: > 0 } cleanerUserId
                ? [cleanerUserId]
                : managerIds ??= (await repository.ListManagerUserIdsAsync(cancellationToken)).ToArray();
            notifications.AddRange(recipientIds.Select(userId => new HousekeepingUrgentNotification(userId, task.Id, roomNumber)));
        }

        return notifications;
    }

    public async Task SendUrgentNotificationsAsync(IReadOnlyCollection<HousekeepingUrgentNotification> notifications, CancellationToken cancellationToken)
    {
        foreach (var notification in notifications.DistinctBy(item => new { item.UserId, item.TaskId }))
        {
            await pushSender.SendAsync(
                notification.UserId,
                "Urgent room cleaning",
                $"Room {notification.RoomNumber} has been reserved and needs cleaning now.",
                $"/housekeeping?taskId={notification.TaskId}",
                notification.TaskId.ToString(),
                cancellationToken);
        }
    }

    private async Task SendUrgentTaskNotificationAsync(HousekeepingTask task, string? assignedCleanerUserId, CancellationToken cancellationToken)
    {
        var recipientIds = !string.IsNullOrWhiteSpace(assignedCleanerUserId)
            ? [assignedCleanerUserId]
            : await repository.ListManagerUserIdsAsync(cancellationToken);
        var roomNumber = task.Room?.RoomNumber ?? "Room";
        await SendUrgentNotificationsAsync(
            recipientIds.Select(userId => new HousekeepingUrgentNotification(userId, task.Id, roomNumber)).ToArray(),
            cancellationToken);
    }

    public string? GetPushPublicKey() => pushSender.PublicKey;

    public async Task RegisterPushSubscriptionAsync(string userId, WebPushSubscriptionRequest request, CancellationToken cancellationToken)
    {
        if (pushSender.PublicKey is null) throw new InvalidOperationException("Push notifications are not configured.");
        if (!Uri.TryCreate(request.Endpoint, UriKind.Absolute, out var endpoint)
            || endpoint.Scheme != Uri.UriSchemeHttps
            || endpoint.IsLoopback
            || endpoint.IsFile)
        {
            throw new ArgumentException("The push endpoint must be an HTTPS address.", nameof(request));
        }

        var existing = await repository.FindSubscriptionByEndpointAsync(request.Endpoint, cancellationToken);
        if (existing is not null)
        {
            if (existing.UserId != userId) throw new InvalidOperationException("This push endpoint is already registered to another user.");
            return;
        }

        repository.AddSubscription(new WebPushSubscription(userId, request.Endpoint, request.P256dh, request.Auth));
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RemovePushSubscriptionAsync(string userId, string endpoint, CancellationToken cancellationToken)
    {
        var existing = await repository.FindSubscriptionByEndpointAsync(endpoint, cancellationToken);
        if (existing is null) return;
        if (existing.UserId != userId) throw new ForbiddenAccessException();
        repository.RemoveSubscription(existing);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Employee?> ChooseNextCleanerAsync(IReadOnlyList<Employee> cleaners, CancellationToken cancellationToken)
        => ChooseNextCleaner(cleaners, cleaners.Count > 0 ? await repository.GetLastRoundRobinEmployeeIdAsync(cancellationToken) : null);

    private static Employee? ChooseNextCleaner(IReadOnlyList<Employee> cleaners, Guid? lastEmployeeId)
    {
        if (cleaners.Count == 0) return null;
        var lastIndex = lastEmployeeId.HasValue
            ? Enumerable.Range(0, cleaners.Count).FirstOrDefault(index => cleaners[index].Id == lastEmployeeId.Value, -1)
            : -1;
        return cleaners[(lastIndex + 1) % cleaners.Count];
    }

    private async Task<HousekeepingTask> FindTaskAsync(Guid id, CancellationToken cancellationToken)
        => await repository.FindTaskByIdAsync(id, cancellationToken) ?? throw new ResourceNotFoundException("Housekeeping task", id);

    private static HousekeepingTaskDto ToDto(HousekeepingTask item)
        => new(item.Id, item.Type, item.Description, item.RoomId, item.Room?.RoomNumber, item.ReservationId, item.AssignedEmployeeId, item.AssignedEmployee?.Name, item.Status, item.IsUrgent, item.CreatedAtUtc, item.UpdatedAtUtc);
}
