using DotnetHotel.Application.Common;
using DotnetHotel.Domain.Modules.Rooms;

namespace DotnetHotel.Application.Modules.Rooms;

public interface IRoomRepository
{
    Task<PagedResult<Room>> ListAsync(int page, int pageSize, string? search, Guid? roomTypeId, HousekeepingStatus? housekeepingStatus, bool? isActive, CancellationToken cancellationToken);
    Task<Room?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> ExistsByNumberAsync(string roomNumber, Guid? excludingId, CancellationToken cancellationToken);
    Task<bool> HasActiveRoomTypeAsync(Guid roomTypeId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Room>> ListAllAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<Room>> FindByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    void Add(Room room);
    void Remove(Room room);
}
