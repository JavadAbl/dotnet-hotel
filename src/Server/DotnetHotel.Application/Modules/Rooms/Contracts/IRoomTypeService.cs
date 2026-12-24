using DotnetHotel.Application.Common;

namespace DotnetHotel.Application.Modules.Rooms;

public interface IRoomTypeService
{
    Task<PagedResult<RoomTypeDto>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken);
    Task<RoomTypeDto> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<RoomTypeDto> CreateAsync(CreateRoomTypeRequest request, CancellationToken cancellationToken);
    Task<RoomTypeDto> UpdateAsync(Guid id, UpdateRoomTypeRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
