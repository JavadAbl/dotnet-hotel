using DotnetHotel.Domain.Modules.Rooms;

namespace DotnetHotel.Application.Modules.Reception;

public sealed record ReceptionRoomDto(
    Guid RoomId,
    string RoomNumber,
    int Floor,
    string RoomTypeName,
    HousekeepingStatus HousekeepingStatus);
