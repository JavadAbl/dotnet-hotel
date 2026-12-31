using System.Net;
using System.Text.Json;
using DotnetHotel.Application.Modules.Housekeeping;
using DotnetHotel.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WebPush;

namespace DotnetHotel.Infrastructure.Notifications;

public sealed class WebPushNotificationSender(AppDbContext db, IOptions<WebPushOptions> options, ILogger<WebPushNotificationSender> logger) : IHousekeepingPushSender
{
    private readonly WebPushOptions _options = options.Value;

    public string? PublicKey => _options.IsConfigured ? _options.PublicKey : null;

    public async Task SendAsync(string userId, string title, string body, string url, string tag, CancellationToken cancellationToken)
    {
        if (!_options.IsConfigured) return;

        try
        {
            var subscriptions = await db.WebPushSubscriptions
                .Where(item => item.UserId == userId)
                .ToListAsync(cancellationToken);
            if (subscriptions.Count == 0) return;

            var client = new WebPushClient();
            var vapidDetails = new VapidDetails(_options.Subject, _options.PublicKey, _options.PrivateKey);
            var payload = JsonSerializer.Serialize(new { title, body, url, tag });
            foreach (var item in subscriptions)
            {
                var subscription = new PushSubscription(item.Endpoint, item.P256dh, item.Auth);
                try
                {
                    await client.SendNotificationAsync(subscription, payload, vapidDetails);
                }
                catch (WebPushException exception) when (exception.StatusCode is HttpStatusCode.Gone or HttpStatusCode.NotFound)
                {
                    db.WebPushSubscriptions.Remove(item);
                }
                catch (Exception exception) when (exception is not OperationCanceledException)
                {
                    logger.LogWarning(exception, "Could not send a housekeeping push notification to user {UserId}.", userId);
                }
            }

            await db.SaveChangesAsync(cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogWarning(exception, "Could not deliver housekeeping push notifications or clean up subscriptions for user {UserId}.", userId);
        }
    }
}
