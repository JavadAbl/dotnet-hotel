using DotnetHotel.Domain.Modules.Rooms;

namespace DotnetHotel.Application.Modules.Rooms;

public sealed record RoomDto(
    Guid Id,
    string RoomNumber,
    int Floor,
    Guid RoomTypeId,
    string RoomTypeName,
    HousekeepingStatus HousekeepingStatus,
    bool IsActive,
    int GridRow,
    int GridColumn,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc);
