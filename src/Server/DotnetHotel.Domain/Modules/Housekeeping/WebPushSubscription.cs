namespace DotnetHotel.Domain.Modules.Housekeeping;

public sealed class WebPushSubscription
{
    private WebPushSubscription() { }

    public WebPushSubscription(string userId, string endpoint, string p256dh, string auth)
    {
        Id = Guid.NewGuid();
        UserId = NormalizeRequired(userId, "User ID", 450);
        Endpoint = NormalizeRequired(endpoint, "Push endpoint", 2048);
        P256dh = NormalizeRequired(p256dh, "Push public key", 512);
        Auth = NormalizeRequired(auth, "Push authentication secret", 512);
        CreatedAtUtc = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public string Endpoint { get; private set; } = string.Empty;
    public string P256dh { get; private set; } = string.Empty;
    public string Auth { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; private set; }

    private static string NormalizeRequired(string value, string field, int maxLength)
    {
        var normalized = value?.Trim();
        if (string.IsNullOrWhiteSpace(normalized)) throw new ArgumentException($"{field} is required.", nameof(value));
        if (normalized.Length > maxLength) throw new ArgumentException($"{field} cannot exceed {maxLength} characters.", nameof(value));
        return normalized;
    }
}
