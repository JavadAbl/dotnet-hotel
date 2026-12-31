using DotnetHotel.Domain.Modules.Reservations;
using DotnetHotel.Domain.Modules.Housekeeping;

namespace DotnetHotel.Application.Modules.Housekeeping;

public interface IHousekeepingService
{
    Task<IReadOnlyList<HousekeepingTaskDto>> ListTasksAsync(string userId, bool isManager, CancellationToken cancellationToken);
    Task<IReadOnlyList<HousekeepingCleanerDto>> ListCleanersAsync(CancellationToken cancellationToken);
    Task<IReadOnlySet<Guid>> ListRoomsWithOpenCheckoutTasksAsync(CancellationToken cancellationToken);
    Task<HousekeepingTaskDto> CreateCustomTaskAsync(CreateHousekeepingTaskRequest request, string createdByUserId, CancellationToken cancellationToken);
    Task<HousekeepingTaskDto> SetStatusAsync(Guid id, HousekeepingTaskStatus status, string userId, bool isManager, CancellationToken cancellationToken);
    Task<HousekeepingTaskDto> AssignAsync(Guid id, Guid? employeeId, CancellationToken cancellationToken);
    Task<HousekeepingTaskDto> ReopenAsync(Guid id, CancellationToken cancellationToken);
    Task CreateCheckoutTasksAsync(Reservation reservation, CancellationToken cancellationToken);
    Task<IReadOnlyList<HousekeepingUrgentNotification>> MarkRoomsUrgentAsync(IReadOnlyCollection<Guid> roomIds, CancellationToken cancellationToken);
    Task SendUrgentNotificationsAsync(IReadOnlyCollection<HousekeepingUrgentNotification> notifications, CancellationToken cancellationToken);
    string? GetPushPublicKey();
    Task RegisterPushSubscriptionAsync(string userId, WebPushSubscriptionRequest request, CancellationToken cancellationToken);
    Task RemovePushSubscriptionAsync(string userId, string endpoint, CancellationToken cancellationToken);
}
