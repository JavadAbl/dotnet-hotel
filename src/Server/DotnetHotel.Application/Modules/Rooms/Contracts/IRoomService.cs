using DotnetHotel.Application.Common;
using DotnetHotel.Domain.Modules.Rooms;

namespace DotnetHotel.Application.Modules.Rooms;

public interface IRoomService
{
    Task<PagedResult<RoomDto>> ListAsync(int page, int pageSize, string? search, Guid? roomTypeId, HousekeepingStatus? housekeepingStatus, bool? isActive, CancellationToken cancellationToken);
    Task<RoomDto> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<RoomDto> CreateAsync(CreateRoomRequest request, CancellationToken cancellationToken);
    Task<RoomDto> UpdateAsync(Guid id, UpdateRoomRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
