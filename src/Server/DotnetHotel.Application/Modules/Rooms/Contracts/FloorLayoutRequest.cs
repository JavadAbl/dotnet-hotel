namespace DotnetHotel.Application.Modules.Rooms;

public sealed record FloorLayoutRequest(IReadOnlyList<FloorSetupRequest> Floors);

public sealed record FloorSetupRequest(int Number, int RoomCount, string? Name = null);
