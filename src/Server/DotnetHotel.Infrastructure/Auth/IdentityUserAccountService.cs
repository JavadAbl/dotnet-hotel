using DotnetHotel.Application.Auth;
using Microsoft.AspNetCore.Identity;

namespace DotnetHotel.Infrastructure.Auth;

public sealed class IdentityUserAccountService(UserManager<IdentityUser> userManager) : IUserAccountService
{
    public async Task<UserAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByEmailAsync(email);
        return ToAccount(user);
    }

    public async Task<UserAccount?> FindByIdAsync(string userId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId);
        return ToAccount(user);
    }

    public async Task<UserAccount> CreateAsync(string email, string password, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var normalizedEmail = email.Trim();
        var user = new IdentityUser
        {
            UserName = normalizedEmail,
            Email = normalizedEmail,
            EmailConfirmed = true
        };
        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            throw new UserAccountCreationException(string.Join(" ", result.Errors.Select(error => error.Description)));
        }

        return new UserAccount(user.Id, normalizedEmail);
    }

    public async Task<bool> ValidatePasswordAsync(UserAccount account, string password, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(account.Id);
        return user is not null && await userManager.CheckPasswordAsync(user, password);
    }

    public async Task<IReadOnlyList<string>> GetRolesAsync(UserAccount account, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(account.Id);
        return user is null ? [] : (await userManager.GetRolesAsync(user)).ToArray();
    }

    private static UserAccount? ToAccount(IdentityUser? user)
        => user is null ? null : new UserAccount(user.Id, user.Email ?? user.UserName ?? string.Empty);
}
