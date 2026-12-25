namespace DotnetHotel.Application.Modules.Rooms;

public sealed record CreateRoomTypeRequest(string Name, string? Description, int MaximumOccupancy, string? BedConfiguration, decimal DailyRate = 0m);
