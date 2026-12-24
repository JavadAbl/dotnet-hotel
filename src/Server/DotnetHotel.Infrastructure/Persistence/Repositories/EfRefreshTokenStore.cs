using DotnetHotel.Application.Auth;
using DotnetHotel.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DotnetHotel.Infrastructure.Persistence.Repositories;

public sealed class EfRefreshTokenStore(AppDbContext db) : IRefreshTokenStore
{
    public async Task<RefreshTokenRecord?> FindByHashAsync(string tokenHash, CancellationToken cancellationToken)
    {
        var token = await db.RefreshTokens.SingleOrDefaultAsync(item => item.TokenHash == tokenHash, cancellationToken);
        return token is null
            ? null
            : new RefreshTokenRecord(token.Id, token.UserId, token.TokenHash, token.CreatedAtUtc, token.ExpiresAtUtc, token.RevokedAtUtc);
    }

    public void Add(RefreshTokenRecord token)
    {
        db.RefreshTokens.Add(new RefreshToken
        {
            Id = token.Id,
            UserId = token.UserId,
            TokenHash = token.TokenHash,
            CreatedAtUtc = token.CreatedAtUtc,
            ExpiresAtUtc = token.ExpiresAtUtc,
            RevokedAtUtc = token.RevokedAtUtc
        });
    }

    public async Task RevokeAsync(Guid tokenId, DateTimeOffset revokedAtUtc, CancellationToken cancellationToken)
    {
        var token = await db.RefreshTokens.SingleOrDefaultAsync(item => item.Id == tokenId, cancellationToken);
        if (token is not null && token.RevokedAtUtc is null)
        {
            token.RevokedAtUtc = revokedAtUtc;
        }
    }
}
