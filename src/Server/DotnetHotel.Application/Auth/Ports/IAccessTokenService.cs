namespace DotnetHotel.Application.Auth;

public interface IAccessTokenService
{
    AccessTokenResult CreateAccessToken(string userId, string email, IEnumerable<string> roles);
}
