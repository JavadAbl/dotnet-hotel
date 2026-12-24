namespace DotnetHotel.Application.Auth;

public interface IRefreshTokenService
{
    string CreateRefreshToken();
    string HashRefreshToken(string token);
    DateTimeOffset GetRefreshTokenExpiration(DateTimeOffset createdAtUtc);
}
