namespace DotnetHotel.Application.Modules.Guests;

public sealed record GuestDto(
    Guid Id,
    string Name,
    string Email,
    string? Phone,
    string? Nationality,
    DateOnly? DateOfBirth,
    string? Address,
    string? IdentityDocumentType,
    string? IdentityDocumentNumber,
    string? Notes,
    bool IsActive,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc);
