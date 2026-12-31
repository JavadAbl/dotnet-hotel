using DotnetHotel.Domain.Modules.Housekeeping;

namespace DotnetHotel.Application.Modules.Housekeeping;

public sealed record HousekeepingTaskDto(
    Guid Id,
    HousekeepingTaskType Type,
    string Description,
    Guid? RoomId,
    string? RoomNumber,
    Guid? ReservationId,
    Guid? AssignedEmployeeId,
    string? AssignedEmployeeName,
    HousekeepingTaskStatus Status,
    bool IsUrgent,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc);

public sealed record HousekeepingCleanerDto(Guid Id, string Name, string Email);

public sealed record CreateHousekeepingTaskRequest(string Description, Guid? RoomId, Guid? AssignedEmployeeId);

public sealed record UpdateHousekeepingTaskStatusRequest(HousekeepingTaskStatus Status);

public sealed record AssignHousekeepingTaskRequest(Guid? EmployeeId);

public sealed record WebPushSubscriptionRequest(string Endpoint, string P256dh, string Auth);

public sealed record RemoveWebPushSubscriptionRequest(string Endpoint);

public sealed record HousekeepingUrgentNotification(string UserId, Guid TaskId, string RoomNumber);
