namespace DotnetHotel.Application.Auth;

public sealed record AuthResult(string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc, string RefreshToken);
