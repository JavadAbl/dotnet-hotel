namespace DotnetHotel.Application.Modules.Guests;

public sealed record UpdateGuestRequest(
    string Name,
    string Email,
    string? Phone,
    string? Nationality,
    DateOnly? DateOfBirth,
    string? Address,
    string? IdentityDocumentType,
    string? IdentityDocumentNumber,
    string? Notes,
    bool IsActive);
