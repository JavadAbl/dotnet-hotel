using DotnetHotel.Application.Common;
using DotnetHotel.Domain.Modules.Rooms;

namespace DotnetHotel.Application.Modules.Rooms;

public sealed record RoomTypeDto(Guid Id, string Name, string? Description, int MaximumOccupancy, string? BedConfiguration, bool IsActive, DateTimeOffset CreatedAtUtc, DateTimeOffset UpdatedAtUtc);
public sealed record CreateRoomTypeRequest(string Name, string? Description, int MaximumOccupancy, string? BedConfiguration);
public sealed record UpdateRoomTypeRequest(string Name, string? Description, int MaximumOccupancy, string? BedConfiguration, bool IsActive);

public sealed record RoomDto(
    Guid Id,
    string RoomNumber,
    int Floor,
    Guid RoomTypeId,
    string RoomTypeName,
    HousekeepingStatus HousekeepingStatus,
    bool IsActive,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc);

public sealed record CreateRoomRequest(string RoomNumber, int Floor, Guid RoomTypeId, HousekeepingStatus HousekeepingStatus = HousekeepingStatus.Available);
public sealed record UpdateRoomRequest(string RoomNumber, int Floor, Guid RoomTypeId, HousekeepingStatus HousekeepingStatus, bool IsActive);

public interface IRoomTypeService
{
    Task<PagedResult<RoomTypeDto>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken);
    Task<RoomTypeDto> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<RoomTypeDto> CreateAsync(CreateRoomTypeRequest request, CancellationToken cancellationToken);
    Task<RoomTypeDto> UpdateAsync(Guid id, UpdateRoomTypeRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}

public interface IRoomService
{
    Task<PagedResult<RoomDto>> ListAsync(int page, int pageSize, string? search, Guid? roomTypeId, HousekeepingStatus? housekeepingStatus, bool? isActive, CancellationToken cancellationToken);
    Task<RoomDto> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<RoomDto> CreateAsync(CreateRoomRequest request, CancellationToken cancellationToken);
    Task<RoomDto> UpdateAsync(Guid id, UpdateRoomRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
