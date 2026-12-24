using DotnetHotel.Application.Common;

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

public interface IGuestService
{
    Task<PagedResult<GuestDto>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken);
    Task<GuestDto> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<GuestDto> CreateAsync(CreateGuestRequest request, CancellationToken cancellationToken);
    Task<GuestDto> UpdateAsync(Guid id, UpdateGuestRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
