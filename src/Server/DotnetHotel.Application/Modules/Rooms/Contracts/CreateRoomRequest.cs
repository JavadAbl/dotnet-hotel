using DotnetHotel.Domain.Modules.Rooms;

namespace DotnetHotel.Application.Modules.Rooms;

public sealed record CreateRoomRequest(string RoomNumber, int Floor, Guid RoomTypeId, HousekeepingStatus HousekeepingStatus = HousekeepingStatus.Available);
