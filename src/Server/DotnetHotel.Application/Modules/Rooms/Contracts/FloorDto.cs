namespace DotnetHotel.Application.Modules.Rooms;

public sealed record FloorDto(Guid Id, int Number, string Name, bool IsActive, IReadOnlyList<RoomDto> Rooms);
