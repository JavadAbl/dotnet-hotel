namespace DotnetHotel.Domain.Modules.Rooms;

public sealed class Floor
{
    private Floor() { }

    public Floor(int number, string? name = null)
    {
        if (number < 1) throw new ArgumentOutOfRangeException(nameof(number));
        Id = Guid.NewGuid();
        Number = number;
        Name = string.IsNullOrWhiteSpace(name) ? $"Floor {number}" : name.Trim();
        IsActive = true;
        CreatedAtUtc = DateTimeOffset.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public Guid Id { get; private set; }
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public void Update(string? name, bool isActive)
    {
        Name = string.IsNullOrWhiteSpace(name) ? $"Floor {Number}" : name.Trim();
        IsActive = isActive;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }
}
