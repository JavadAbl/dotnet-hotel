namespace DotnetHotel.Application.Modules.Rooms;

public sealed record RoomTypeDto(Guid Id, string Name, string? Description, int MaximumOccupancy, string? BedConfiguration, bool IsActive, DateTimeOffset CreatedAtUtc, DateTimeOffset UpdatedAtUtc, decimal DailyRate = 0m);
