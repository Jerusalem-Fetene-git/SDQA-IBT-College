// Ai/DisabledAiClient.cs
using AddisEats.Api.Notifications;

namespace AddisEats.Api.Ai;

public class DisabledAiClient : IAiClient
{
    public Task<Result<Classification>> ClassifyComplaintAsync(string text, CancellationToken ct) =>
        Task.FromResult(Result<Classification>.Fail("AI_DISABLED", "AI classification disabled by feature flag."));
}