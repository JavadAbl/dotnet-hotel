namespace DotnetHotel.Application.Auth;

public sealed class UserAccountCreationException(string message) : InvalidOperationException(message);
