using AddisEats.Api.Notifications;

namespace AddisEats.Api.Ai;

public enum ComplaintCategory
{
    Late,
    MissingItem,
    FoodQuality,
    Payment,
    Courier,
    Other
}

public record Classification(ComplaintCategory Category, double Confidence);

public interface IAiClient
{
    Task<Result<Classification>> ClassifyComplaintAsync(string text, CancellationToken ct);
}