namespace DotnetHotel.Domain.Modules.Rooms;

public enum HousekeepingStatus
{
    Available,
    Occupied,
    Cleaning,
    Maintenance
}

public sealed class Room
{
    private Room() { }

    public Room(string roomNumber, int floor, Guid roomTypeId, HousekeepingStatus housekeepingStatus = HousekeepingStatus.Available)
    {
        Id = Guid.NewGuid();
        RoomNumber = NormalizeRequired(roomNumber, 50);
        Floor = floor;
        RoomTypeId = roomTypeId;
        HousekeepingStatus = housekeepingStatus;
        IsActive = true;
        CreatedAtUtc = DateTimeOffset.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public Guid Id { get; private set; }
    public string RoomNumber { get; private set; } = string.Empty;
    public int Floor { get; private set; }
    public Guid RoomTypeId { get; private set; }
    public HousekeepingStatus HousekeepingStatus { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }
    public RoomType? RoomType { get; private set; }

    public void Update(string roomNumber, int floor, Guid roomTypeId, HousekeepingStatus housekeepingStatus, bool isActive)
    {
        RoomNumber = NormalizeRequired(roomNumber, 50);
        Floor = floor;
        RoomTypeId = roomTypeId;
        HousekeepingStatus = housekeepingStatus;
        IsActive = isActive;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    public void ChangeStatus(HousekeepingStatus status)
    {
        HousekeepingStatus = status;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    private static string NormalizeRequired(string value, int maxLength)
    {
        var normalized = value?.Trim();
        if (string.IsNullOrWhiteSpace(normalized)) throw new ArgumentException("Room number is required.", nameof(value));
        if (normalized.Length > maxLength) throw new ArgumentException($"Room number cannot exceed {maxLength} characters.", nameof(value));
        return normalized;
    }
}
