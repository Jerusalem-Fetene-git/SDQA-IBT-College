using AddisEats.Api.Notifications;
using AddisEats.Api.Services;

namespace AddisEats.Api.Jobs;

public class DailyDigestJob : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly InMemoryStore _store;
    private readonly ILogger<DailyDigestJob> _logger;

    public DailyDigestJob(
        IServiceScopeFactory scopes,
        InMemoryStore store,
        ILogger<DailyDigestJob> logger)
    {
        _scopes = scopes;
        _store = store;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = ComputeDelayUntilNext2100Addis(DateTime.UtcNow);
            _logger.LogInformation("DailyDigestJob sleeping for {Delay} until 21:00 Addis time.", delay);

            try
            {
                await Task.Delay(delay, stoppingToken);
                await SendDigestsAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DailyDigestJob failed.");
            }
        }
    }

    public static TimeSpan ComputeDelayUntilNext2100Addis(DateTime utcNow)
    {
        var tz = ResolveAddisTimeZone();
        var addisNow = TimeZoneInfo.ConvertTimeFromUtc(
            DateTime.SpecifyKind(utcNow, DateTimeKind.Utc), tz);

        var targetLocal = new DateTime(addisNow.Year, addisNow.Month, addisNow.Day, 21, 0, 0);
        if (addisNow >= targetLocal)
            targetLocal = targetLocal.AddDays(1);

        var targetUtc = TimeZoneInfo.ConvertTimeToUtc(targetLocal, tz);
        var delay = targetUtc - utcNow;
        return delay < TimeSpan.Zero ? TimeSpan.Zero : delay;
    }

    private async Task SendDigestsAsync(CancellationToken stoppingToken)
    {
        var drained = new List<DigestEntry>();
        while (_store.DailyDigestEntries.TryDequeue(out var entry))
            drained.Add(entry);

        if (drained.Count == 0)
        {
            _logger.LogInformation("DailyDigestJob ran at 21:00 Addis time with 0 pending deliveries.");
            return;
        }

        await using var scope = _scopes.CreateAsyncScope();
        var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();
        var templates = scope.ServiceProvider.GetRequiredService<TemplateRenderer>();
        var addisDate = Formatting.ToAddisLocal(DateTime.UtcNow).ToString("yyyy-MM-dd");

        foreach (var group in drained.GroupBy(d => d.RestaurantId))
        {
            if (stoppingToken.IsCancellationRequested) break;

            if (!_store.Restaurants.TryGetValue(group.Key, out var restaurant)) continue;
            if (!_store.Users.TryGetValue(restaurant.OwnerId, out var owner)) continue;

            var totalEtb = Formatting.FormatEtb(group.Sum(x => x.TotalEtb));
            var count = group.Count().ToString();

            var (html, text) = templates.RenderEmail(
                "restaurant-daily-digest",
                "en",
                new Dictionary<string, string>
                {
                    ["RestaurantName"] = restaurant.Name,
                    ["Date"] = addisDate,
                    ["DeliveredCount"] = count,
                    ["TotalEtb"] = totalEtb
                });

            var idempotencyKey = $"DailyDigest:{restaurant.Id}:{addisDate}";
            if (_store.SentNotifications.ContainsKey(idempotencyKey))
                continue;

            var result = await emailSender.SendAsync(new EmailMessage(
                To: owner.Email,
                Subject: "Addis Eats — Daily Delivery Digest",
                HtmlBody: html,
                TextBody: text,
                ReplyTo: "support@addiseats.example.com",
                IdempotencyKey: idempotencyKey),
                stoppingToken);

            if (result.IsSuccess)
            {
                _store.SentNotifications.TryAdd(idempotencyKey, new SentNotificationRecord(
                    idempotencyKey,
                    "DailyDigest",
                    "email",
                    owner.Id,
                    result.Value!,
                    Guid.NewGuid().ToString("N"),
                    DateTime.UtcNow));
            }
        }
    }

    private static TimeZoneInfo ResolveAddisTimeZone()
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById("Africa/Addis_Ababa"); }
        catch (TimeZoneNotFoundException) { return TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time"); }
    }
}