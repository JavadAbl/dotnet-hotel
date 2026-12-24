using DotnetHotel.Application.Auth;
using DotnetHotel.Infrastructure.Persistence;
using DotnetHotel.Infrastructure.Persistence.Repositories;
using DotnetHotel.Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace DotnetHotel.Infrastructure.Auth;

public sealed class AuthService : IAuthService
{
    private readonly IAuthService inner;

    public AuthService(
        UserManager<IdentityUser> userManager,
        AppDbContext db,
        JwtTokenService tokenService,
        IOptions<JwtOptions> jwtOptions)
    {
        _ = jwtOptions;
        inner = new DotnetHotel.Application.Auth.Services.AuthService(
            new IdentityUserAccountService(userManager),
            tokenService,
            tokenService,
            new EfRefreshTokenStore(db),
            new EfUnitOfWork(db));
    }

    public Task<AuthResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
        => inner.LoginAsync(request, cancellationToken);

    public Task<AuthResult> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
        => inner.RefreshAsync(refreshToken, cancellationToken);

    public Task RevokeRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken)
        => inner.RevokeRefreshTokenAsync(refreshToken, cancellationToken);

    public Task<CurrentUserDto?> GetCurrentUserAsync(string userId, CancellationToken cancellationToken)
        => inner.GetCurrentUserAsync(userId, cancellationToken);
}
