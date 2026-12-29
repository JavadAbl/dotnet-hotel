using DotnetHotel.Application.Auth;
using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Employees;

namespace DotnetHotel.Application.Auth.Services;

public sealed class AuthService(
    IUserAccountService userAccountService,
    IAccessTokenService accessTokenService,
    IRefreshTokenService refreshTokenService,
    IRefreshTokenStore refreshTokenStore,
    IUnitOfWork unitOfWork,
    IEmployeeRepository employeeRepository) : IAuthService
{
    public async Task<AuthResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await userAccountService.FindByEmailAsync(request.Email.Trim(), cancellationToken);
        if (user is null || !await userAccountService.ValidatePasswordAsync(user, request.Password, cancellationToken))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        return await IssueTokensAsync(user, cancellationToken);
    }

    public async Task<AuthResult> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var tokenHash = refreshTokenService.HashRefreshToken(refreshToken);
        var stored = await refreshTokenStore.FindByHashAsync(tokenHash, cancellationToken);
        if (stored is null || stored.RevokedAtUtc is not null || stored.ExpiresAtUtc <= DateTimeOffset.UtcNow)
        {
            throw new UnauthorizedAccessException("The refresh token is invalid or expired.");
        }

        await refreshTokenStore.RevokeAsync(stored.Id, DateTimeOffset.UtcNow, cancellationToken);
        var user = await userAccountService.FindByIdAsync(stored.UserId, cancellationToken)
            ?? throw new UnauthorizedAccessException("The refresh token user no longer exists.");
        return await IssueTokensAsync(user, cancellationToken);
    }

    public async Task RevokeRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var tokenHash = refreshTokenService.HashRefreshToken(refreshToken);
        var stored = await refreshTokenStore.FindByHashAsync(tokenHash, cancellationToken);
        if (stored is not null && stored.RevokedAtUtc is null)
        {
            await refreshTokenStore.RevokeAsync(stored.Id, DateTimeOffset.UtcNow, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<CurrentUserDto?> GetCurrentUserAsync(string userId, CancellationToken cancellationToken)
    {
        var user = await userAccountService.FindByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return null;
        }

        var roles = await userAccountService.GetRolesAsync(user, cancellationToken);
        var employeeTypes = await employeeRepository.ListActiveEmployeeTypeNamesByIdentityUserIdAsync(user.Id, cancellationToken);
        return new CurrentUserDto(user.Id, user.Email, roles, employeeTypes);
    }

    private async Task<AuthResult> IssueTokensAsync(UserAccount user, CancellationToken cancellationToken)
    {
        var roles = await userAccountService.GetRolesAsync(user, cancellationToken);
        var employeeTypes = await employeeRepository.ListActiveEmployeeTypeNamesByIdentityUserIdAsync(user.Id, cancellationToken);
        var tokenRoles = roles.Concat(employeeTypes.Select(type => $"EmployeeType:{type}")).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        var accessToken = accessTokenService.CreateAccessToken(user.Id, user.Email, tokenRoles);
        var refreshToken = refreshTokenService.CreateRefreshToken();
        var createdAtUtc = DateTimeOffset.UtcNow;
        refreshTokenStore.Add(new RefreshTokenRecord(
            Guid.NewGuid(),
            user.Id,
            refreshTokenService.HashRefreshToken(refreshToken),
            createdAtUtc,
            refreshTokenService.GetRefreshTokenExpiration(createdAtUtc)));
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new AuthResult(accessToken.Token, accessToken.ExpiresAtUtc, refreshToken);
    }
}
