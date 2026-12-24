namespace DotnetHotel.Application.Auth;

public sealed record AccessTokenResult(string Token, DateTimeOffset ExpiresAtUtc);
