namespace DotnetHotel.Domain.Modules.Guests;

public sealed class Guest
{
    private Guest() { }

    public Guest(
        string name,
        string email,
        string? phone = null,
        string? nationality = null,
        DateOnly? dateOfBirth = null,
        string? address = null,
        string? identityDocumentType = null,
        string? identityDocumentNumber = null,
        string? notes = null)
    {
        Id = Guid.NewGuid();
        Name = NormalizeRequired(name, "Guest name", 200);
        Email = NormalizeEmail(email);
        Phone = Normalize(phone, 50);
        Nationality = Normalize(nationality, 100);
        DateOfBirth = dateOfBirth;
        Address = Normalize(address, 1000);
        IdentityDocumentType = Normalize(identityDocumentType, 100);
        IdentityDocumentNumber = Normalize(identityDocumentNumber, 200);
        Notes = Normalize(notes, 4000);
        IsActive = true;
        CreatedAtUtc = DateTimeOffset.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string? Nationality { get; private set; }
    public DateOnly? DateOfBirth { get; private set; }
    public string? Address { get; private set; }
    public string? AddressText => Address;
    public string? IdentityDocumentType { get; private set; }
    public string? IdentityDocumentNumber { get; private set; }
    public string? Notes { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public void Update(
        string name,
        string email,
        string? phone,
        string? nationality,
        DateOnly? dateOfBirth,
        string? address,
        string? identityDocumentType,
        string? identityDocumentNumber,
        string? notes,
        bool isActive)
    {
        Name = NormalizeRequired(name, "Guest name", 200);
        Email = NormalizeEmail(email);
        Phone = Normalize(phone, 50);
        Nationality = Normalize(nationality, 100);
        DateOfBirth = dateOfBirth;
        Address = Normalize(address, 1000);
        IdentityDocumentType = Normalize(identityDocumentType, 100);
        IdentityDocumentNumber = Normalize(identityDocumentNumber, 200);
        Notes = Normalize(notes, 4000);
        IsActive = isActive;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    private static string NormalizeRequired(string value, string field, int maxLength)
    {
        var normalized = value?.Trim();
        if (string.IsNullOrWhiteSpace(normalized)) throw new ArgumentException($"{field} is required.", nameof(value));
        if (normalized.Length > maxLength) throw new ArgumentException($"{field} cannot exceed {maxLength} characters.", nameof(value));
        return normalized;
    }

    private static string NormalizeEmail(string value)
    {
        var email = NormalizeRequired(value, "Guest email", 320);
        if (!email.Contains('@', StringComparison.Ordinal)) throw new ArgumentException("A valid guest email is required.", nameof(value));
        return email;
    }

    private static string? Normalize(string? value, int maxLength)
    {
        var normalized = value?.Trim();
        if (string.IsNullOrWhiteSpace(normalized)) return null;
        if (normalized.Length > maxLength) throw new ArgumentException($"A value cannot exceed {maxLength} characters.", nameof(value));
        return normalized;
    }
}
