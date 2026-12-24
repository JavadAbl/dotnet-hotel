using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using DotnetHotel.Application.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace DotnetHotel.Infrastructure.Security;

public sealed class JwtTokenService(IOptions<JwtOptions> options) : IAccessTokenService, IRefreshTokenService
{
    private readonly JwtOptions options = options.Value;

    public (string Token, DateTimeOffset ExpiresAtUtc) CreateAccessToken(string userId, string email, IEnumerable<string> roles)
    {
        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(options.AccessTokenMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId),
            new(JwtRegisteredClaimNames.Email, email),
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Email, email)
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Key)),
            SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims: claims,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }

    AccessTokenResult IAccessTokenService.CreateAccessToken(string userId, string email, IEnumerable<string> roles)
    {
        var result = CreateAccessToken(userId, email, roles);
        return new AccessTokenResult(result.Token, result.ExpiresAtUtc);
    }

    public string CreateRefreshToken() => Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(64));

    public string HashRefreshToken(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hash);
    }

    public DateTimeOffset GetRefreshTokenExpiration(DateTimeOffset createdAtUtc)
        => createdAtUtc.AddDays(options.RefreshTokenDays);
}
