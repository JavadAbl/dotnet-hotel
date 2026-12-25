using DotnetHotel.Application.Common;
using DotnetHotel.Domain.Modules.Rooms;

namespace DotnetHotel.Application.Modules.Rooms;

public interface IRoomTypeRepository
{
    Task<RoomType?> FindFirstActiveAsync(CancellationToken cancellationToken);
    Task<bool> ExistsActiveAsync(Guid id, CancellationToken cancellationToken);
    Task<PagedResult<RoomType>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken);
    Task<RoomType?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> ExistsByNameAsync(string name, Guid? excludingId, CancellationToken cancellationToken);
    Task<bool> HasRoomsAsync(Guid id, CancellationToken cancellationToken);
    void Add(RoomType roomType);
    void Remove(RoomType roomType);
}
