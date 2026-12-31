using DotnetHotel.Application.Modules.Housekeeping;
using DotnetHotel.Domain.Modules.Employees;
using DotnetHotel.Domain.Modules.Housekeeping;
using DotnetHotel.Domain.Modules.Rooms;
using Microsoft.EntityFrameworkCore;

namespace DotnetHotel.Infrastructure.Persistence.Repositories;

public sealed class EfHousekeepingRepository(AppDbContext db) : IHousekeepingRepository
{
    public async Task<IReadOnlyList<HousekeepingTask>> ListTasksAsync(string? assignedUserId, bool includeAll, CancellationToken cancellationToken)
    {
        var query = db.HousekeepingTasks.AsNoTracking()
            .Include(item => item.Room)
            .Include(item => item.AssignedEmployee)
            .AsQueryable();
        if (!includeAll)
        {
            query = query.Where(item => item.AssignedEmployee != null && item.AssignedEmployee.IdentityUserId == assignedUserId);
        }

        return await query.OrderBy(item => item.Status == HousekeepingTaskStatus.Done)
            .ThenByDescending(item => item.IsUrgent)
            .ThenBy(item => item.Status)
            .ThenByDescending(item => item.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task<HousekeepingTask?> FindTaskByIdAsync(Guid id, CancellationToken cancellationToken)
        => db.HousekeepingTasks
            .Include(item => item.Room)
            .Include(item => item.AssignedEmployee)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

    public Task<bool> CheckoutTaskExistsAsync(Guid reservationId, Guid roomId, CancellationToken cancellationToken)
        => db.HousekeepingTasks.AnyAsync(item => item.Type == HousekeepingTaskType.CheckoutCleaning
            && item.ReservationId == reservationId
            && item.RoomId == roomId, cancellationToken);

    public Task<Guid?> GetLastRoundRobinEmployeeIdAsync(CancellationToken cancellationToken)
        => db.HousekeepingTasks.AsNoTracking()
            .Where(item => item.AssignedByRoundRobin && item.AssignedEmployeeId != null)
            .OrderByDescending(item => item.CreatedAtUtc)
            .ThenByDescending(item => item.Id)
            .Select(item => item.AssignedEmployeeId)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<Employee>> ListEligibleCleanersAsync(CancellationToken cancellationToken)
    {
        var cleanerTypeId = await db.EmployeeTypes.AsNoTracking()
            .Where(item => item.IsActive && item.Name == "Room Cleaner")
            .Select(item => (Guid?)item.Id)
            .SingleOrDefaultAsync(cancellationToken);
        if (!cleanerTypeId.HasValue) return [];

        return await db.Employees.AsNoTracking()
            .Where(item => item.IsActive && item.IdentityUserId != null
                && item.TypeAssignments.Any(assignment => assignment.EmployeeTypeId == cleanerTypeId.Value))
            .OrderBy(item => item.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Employee?> FindEligibleCleanerAsync(Guid employeeId, CancellationToken cancellationToken)
        => (await ListEligibleCleanersAsync(cancellationToken)).SingleOrDefault(item => item.Id == employeeId);

    public Task<Room?> FindRoomAsync(Guid roomId, CancellationToken cancellationToken)
        => db.Rooms.AsNoTracking().SingleOrDefaultAsync(item => item.Id == roomId, cancellationToken);

    public async Task<IReadOnlyList<HousekeepingTask>> ListOpenCheckoutTasksByRoomIdsAsync(IReadOnlyCollection<Guid> roomIds, CancellationToken cancellationToken)
    {
        if (roomIds.Count == 0) return [];
        return await db.HousekeepingTasks
            .Include(item => item.Room)
            .Include(item => item.AssignedEmployee)
            .Where(item => item.Type == HousekeepingTaskType.CheckoutCleaning
                && item.RoomId != null
                && roomIds.Contains(item.RoomId.Value)
                && item.Status != HousekeepingTaskStatus.Done)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlySet<Guid>> ListRoomsWithOpenCheckoutTasksAsync(CancellationToken cancellationToken)
        => (await db.HousekeepingTasks.AsNoTracking()
            .Where(item => item.Type == HousekeepingTaskType.CheckoutCleaning
                && item.RoomId != null
                && item.Status != HousekeepingTaskStatus.Done)
            .Select(item => item.RoomId!.Value)
            .Distinct()
            .ToListAsync(cancellationToken))
            .ToHashSet();

    public async Task<IReadOnlyList<string>> ListManagerUserIdsAsync(CancellationToken cancellationToken)
    {
        var adminIds = await (from userRole in db.UserRoles.AsNoTracking()
                              join role in db.Roles.AsNoTracking() on userRole.RoleId equals role.Id
                              where role.Name == "Admin"
                              select userRole.UserId)
            .ToListAsync(cancellationToken);

        var receptionTypeId = await db.EmployeeTypes.AsNoTracking()
            .Where(item => item.IsActive && item.Name == "Reception")
            .Select(item => (Guid?)item.Id)
            .SingleOrDefaultAsync(cancellationToken);
        var receptionIds = receptionTypeId.HasValue
            ? await db.Employees.AsNoTracking()
                .Where(item => item.IsActive && item.IdentityUserId != null
                    && item.TypeAssignments.Any(assignment => assignment.EmployeeTypeId == receptionTypeId.Value))
                .Select(item => item.IdentityUserId!)
                .ToListAsync(cancellationToken)
            : [];
        return adminIds.Concat(receptionIds).Distinct(StringComparer.Ordinal).ToArray();
    }

    public Task<WebPushSubscription?> FindSubscriptionByEndpointAsync(string endpoint, CancellationToken cancellationToken)
        => db.WebPushSubscriptions.SingleOrDefaultAsync(item => item.Endpoint == endpoint, cancellationToken);

    public async Task<IReadOnlyList<WebPushSubscription>> ListSubscriptionsForUserAsync(string userId, CancellationToken cancellationToken)
        => await db.WebPushSubscriptions.Where(item => item.UserId == userId).ToListAsync(cancellationToken);

    public void AddTask(HousekeepingTask task) => db.HousekeepingTasks.Add(task);

    public void AddSubscription(WebPushSubscription subscription) => db.WebPushSubscriptions.Add(subscription);

    public void RemoveSubscription(WebPushSubscription subscription) => db.WebPushSubscriptions.Remove(subscription);

    public void RemoveExpiredSubscription(WebPushSubscription subscription) => db.WebPushSubscriptions.Remove(subscription);
}
