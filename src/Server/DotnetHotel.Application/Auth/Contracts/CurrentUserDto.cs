namespace DotnetHotel.Application.Auth;

public sealed record CurrentUserDto(string Id, string Email, IReadOnlyList<string> Roles);
