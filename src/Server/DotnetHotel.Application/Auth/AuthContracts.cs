namespace DotnetHotel.Application.Auth;

public sealed record RegisterRequest(string Email, string Password);

public sealed record LoginRequest(string Email, string Password);

public sealed record AuthResult(string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc, string RefreshToken);

public sealed record CurrentUserDto(string Id, string Email, IReadOnlyList<string> Roles);

public interface IAuthService
{
    Task<AuthResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);
    Task<AuthResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<AuthResult> RefreshAsync(string refreshToken, CancellationToken cancellationToken);
    Task RevokeRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken);
    Task<CurrentUserDto?> GetCurrentUserAsync(string userId, CancellationToken cancellationToken);
}
