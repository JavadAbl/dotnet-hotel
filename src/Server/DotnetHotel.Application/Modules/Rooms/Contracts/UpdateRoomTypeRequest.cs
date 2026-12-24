namespace DotnetHotel.Application.Modules.Rooms;

public sealed record UpdateRoomTypeRequest(string Name, string? Description, int MaximumOccupancy, string? BedConfiguration, bool IsActive);
