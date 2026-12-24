namespace DotnetHotel.Application.Modules.Guests;

public sealed record CreateGuestRequest(
    string Name,
    string Email,
    string? Phone,
    string? Nationality,
    DateOnly? DateOfBirth,
    string? Address,
    string? IdentityDocumentType,
    string? IdentityDocumentNumber,
    string? Notes);
