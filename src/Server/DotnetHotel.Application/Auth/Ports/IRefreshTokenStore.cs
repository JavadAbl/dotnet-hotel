namespace DotnetHotel.Application.Auth;

public interface IRefreshTokenStore
{
    Task<RefreshTokenRecord?> FindByHashAsync(string tokenHash, CancellationToken cancellationToken);
    void Add(RefreshTokenRecord token);
    Task RevokeAsync(Guid tokenId, DateTimeOffset revokedAtUtc, CancellationToken cancellationToken);
}
