// Events/ComplaintClassificationHandler.cs
using System.Security.Cryptography;
using System.Text;
using AddisEats.Api.Ai;
using AddisEats.Api.Services;
using Microsoft.Extensions.Caching.Memory;

namespace AddisEats.Api.Events;

public class ComplaintClassificationHandler
{
    private readonly InMemoryStore _store;
    private readonly IAiClient _ai;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ComplaintClassificationHandler> _logger;

    public ComplaintClassificationHandler(
        InMemoryStore store,
        IAiClient ai,
        IMemoryCache cache,
        ILogger<ComplaintClassificationHandler> logger)
    {
        _store = store;
        _ai = ai;
        _cache = cache;
        _logger = logger;
    }

    public async Task HandleAsync(ComplaintRaisedEvent e, CancellationToken ct)
    {
        var complaint = _store.Complaints.FirstOrDefault(c => c.Id == e.ComplaintId);
        if (complaint is null) return;

        // 1. Strip PII before hashing or contacting model
        var scrubbed = PiiScrubber.Scrub(complaint.Text);
        _logger.LogInformation(
            "PII scrubbed from complaint before AI call. OriginalLength={OriginalLength}, SanitizedLength={SanitizedLength}, RedactedCount={RedactedCount}, CorrelationId={CorrelationId}",
            scrubbed.OriginalLength, scrubbed.SanitizedLength, scrubbed.RedactedCount, e.CorrelationId);

        // 2. Check cache by SHA-256 hash of scrubbed text
        var cacheKey = $"ai:complaint:{Sha256Hex(scrubbed.SanitizedText)}";
        if (_cache.TryGetValue(cacheKey, out Classification? cached) && cached is not null)
        {
            ApplyClassification(complaint, cached, cacheHit: true);
            _logger.LogInformation(
                "AI classification cache hit. ComplaintId={ComplaintId}, Category={Category}, CorrelationId={CorrelationId}",
                complaint.Id, cached.Category, e.CorrelationId);
            return;
        }

        // 3. Call IAiClient (never cache failures)
        _store.AiProviderCallCount++;
        var result = await _ai.ClassifyComplaintAsync(scrubbed.SanitizedText, ct);

        if (result.IsSuccess && result.Value is not null)
        {
            _cache.Set(cacheKey, result.Value, TimeSpan.FromHours(24));
            ApplyClassification(complaint, result.Value, cacheHit: false);

            _logger.LogInformation(
                "AI complaint classified. ComplaintId={ComplaintId}, Category={Category}, Confidence={Confidence}, ProviderCalls={ProviderCalls}, CorrelationId={CorrelationId}",
                complaint.Id, result.Value.Category, result.Value.Confidence, _store.AiProviderCallCount, e.CorrelationId);
            return;
        }

        // 4. Graceful degradation — fall back quietly to default support queue
        complaint.Status = "QueuedDefault";
        complaint.Category = nameof(ComplaintCategory.Other);
        complaint.Confidence = 0d;
        complaint.SupportQueue = "GeneralSupport";

        _logger.LogWarning(
            "AI classification unavailable; routed to default queue. ComplaintId={ComplaintId}, Code={Code}, CorrelationId={CorrelationId}",
            complaint.Id, result.ErrorCode, e.CorrelationId);
    }

    private static void ApplyClassification(Models.OrderComplaint complaint, Classification classification, bool cacheHit)
    {
        complaint.Status = "Classified";
        complaint.Category = classification.Category.ToString();
        complaint.Confidence = classification.Confidence;
        complaint.CacheHit = cacheHit;
        complaint.SupportQueue = classification.Category switch
        {
            ComplaintCategory.Late or ComplaintCategory.Courier => "LogisticsQueue",
            ComplaintCategory.MissingItem or ComplaintCategory.FoodQuality => "KitchenQualityQueue",
            ComplaintCategory.Payment => "BillingSupportQueue",
            _ => "GeneralSupport"
        };
    }

    private static string Sha256Hex(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}