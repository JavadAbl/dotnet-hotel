namespace DotnetHotel.Application.Auth;

public sealed record RefreshTokenRecord(
    Guid Id,
    string UserId,
    string TokenHash,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset ExpiresAtUtc,
    DateTimeOffset? RevokedAtUtc = null);
