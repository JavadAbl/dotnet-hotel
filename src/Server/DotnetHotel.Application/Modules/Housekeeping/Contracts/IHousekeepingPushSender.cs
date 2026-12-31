namespace DotnetHotel.Application.Modules.Housekeeping;

public interface IHousekeepingPushSender
{
    string? PublicKey { get; }
    Task SendAsync(string userId, string title, string body, string url, string tag, CancellationToken cancellationToken);
}
