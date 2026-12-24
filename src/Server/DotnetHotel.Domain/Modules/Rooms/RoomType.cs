namespace DotnetHotel.Domain.Modules.Rooms;

public sealed class RoomType
{
    private RoomType() { }

    public RoomType(string name, int maximumOccupancy, string? bedConfiguration = null)
        : this(name, null, maximumOccupancy, bedConfiguration)
    {
    }

    public RoomType(string name, string? description, int maximumOccupancy, string? bedConfiguration)
    {
        Id = Guid.NewGuid();
        Name = NormalizeRequired(name, "Room type name", 200);
        Description = Normalize(description, 4000);
        MaximumOccupancy = ValidateOccupancy(maximumOccupancy);
        BedConfiguration = Normalize(bedConfiguration, 500);
        IsActive = true;
        CreatedAtUtc = DateTimeOffset.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public int MaximumOccupancy { get; private set; }
    public string? BedConfiguration { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public void Update(string name, string? description, int maximumOccupancy, string? bedConfiguration, bool isActive)
    {
        Name = NormalizeRequired(name, "Room type name", 200);
        Description = Normalize(description, 4000);
        MaximumOccupancy = ValidateOccupancy(maximumOccupancy);
        BedConfiguration = Normalize(bedConfiguration, 500);
        IsActive = isActive;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    private static int ValidateOccupancy(int value)
    {
        if (value <= 0 || value > 100) throw new ArgumentOutOfRangeException(nameof(value), "Maximum occupancy must be between 1 and 100.");
        return value;
    }

    private static string NormalizeRequired(string value, string field, int maxLength)
    {
        var normalized = value?.Trim();
        if (string.IsNullOrWhiteSpace(normalized)) throw new ArgumentException($"{field} is required.", nameof(value));
        if (normalized.Length > maxLength) throw new ArgumentException($"{field} cannot exceed {maxLength} characters.", nameof(value));
        return normalized;
    }

    private static string? Normalize(string? value, int maxLength)
    {
        var normalized = value?.Trim();
        if (string.IsNullOrWhiteSpace(normalized)) return null;
        if (normalized.Length > maxLength) throw new ArgumentException($"A value cannot exceed {maxLength} characters.", nameof(value));
        return normalized;
    }
}
