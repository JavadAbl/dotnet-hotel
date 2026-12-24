using DotnetHotel.Domain.Modules.Rooms;

namespace DotnetHotel.Application.Modules.Rooms;

public sealed record UpdateRoomRequest(string RoomNumber, int Floor, Guid RoomTypeId, HousekeepingStatus HousekeepingStatus, bool IsActive);
