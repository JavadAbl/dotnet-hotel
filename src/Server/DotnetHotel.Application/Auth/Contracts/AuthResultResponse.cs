namespace DotnetHotel.Application.Auth;

public sealed record AuthResultResponse(string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc);
