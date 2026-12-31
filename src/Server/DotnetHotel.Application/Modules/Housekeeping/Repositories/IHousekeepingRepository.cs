using DotnetHotel.Domain.Modules.Employees;
using DotnetHotel.Domain.Modules.Housekeeping;
using DotnetHotel.Domain.Modules.Rooms;

namespace DotnetHotel.Application.Modules.Housekeeping;

public interface IHousekeepingRepository
{
    Task<IReadOnlyList<HousekeepingTask>> ListTasksAsync(string? assignedUserId, bool includeAll, CancellationToken cancellationToken);
    Task<HousekeepingTask?> FindTaskByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> CheckoutTaskExistsAsync(Guid reservationId, Guid roomId, CancellationToken cancellationToken);
    Task<Guid?> GetLastRoundRobinEmployeeIdAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<Employee>> ListEligibleCleanersAsync(CancellationToken cancellationToken);
    Task<Employee?> FindEligibleCleanerAsync(Guid employeeId, CancellationToken cancellationToken);
    Task<Room?> FindRoomAsync(Guid roomId, CancellationToken cancellationToken);
    Task<IReadOnlyList<HousekeepingTask>> ListOpenCheckoutTasksByRoomIdsAsync(IReadOnlyCollection<Guid> roomIds, CancellationToken cancellationToken);
    Task<IReadOnlySet<Guid>> ListRoomsWithOpenCheckoutTasksAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<string>> ListManagerUserIdsAsync(CancellationToken cancellationToken);
    Task<WebPushSubscription?> FindSubscriptionByEndpointAsync(string endpoint, CancellationToken cancellationToken);
    Task<IReadOnlyList<WebPushSubscription>> ListSubscriptionsForUserAsync(string userId, CancellationToken cancellationToken);
    void AddTask(HousekeepingTask task);
    void AddSubscription(WebPushSubscription subscription);
    void RemoveSubscription(WebPushSubscription subscription);
    void RemoveExpiredSubscription(WebPushSubscription subscription);
}
