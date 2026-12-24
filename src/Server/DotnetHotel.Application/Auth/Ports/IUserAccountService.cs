namespace DotnetHotel.Application.Auth;

public interface IUserAccountService
{
    Task<UserAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken);
    Task<UserAccount?> FindByIdAsync(string userId, CancellationToken cancellationToken);
    Task<UserAccount> CreateAsync(string email, string password, CancellationToken cancellationToken);
    Task<bool> ValidatePasswordAsync(UserAccount account, string password, CancellationToken cancellationToken);
    Task<IReadOnlyList<string>> GetRolesAsync(UserAccount account, CancellationToken cancellationToken);
}
