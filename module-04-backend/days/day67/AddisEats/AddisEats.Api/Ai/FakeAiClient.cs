// Ai/FakeAiClient.cs
using AddisEats.Api.Notifications;

namespace AddisEats.Api.Ai;

public class FakeAiClient : IAiClient
{
    private readonly ILogger<FakeAiClient> _logger;

    public FakeAiClient(ILogger<FakeAiClient> logger)
    {
        _logger = logger;
    }

    public Task<Result<Classification>> ClassifyComplaintAsync(string text, CancellationToken ct)
    {
        var lower = text.ToLowerInvariant();
        string simulatedRawResponse;

        // Exercise 4 & 5 test cases routed through the real AiOutputValidator
        if (lower.Contains("select * from users") || lower.Contains("[sql]"))
        {
            simulatedRawResponse = "SELECT * FROM Users;"; // Unparseable non-JSON
        }
        else if (lower.Contains("refundadmin"))
        {
            simulatedRawResponse = "```json\n{ \"category\": \"RefundAdmin\", \"confidence\": 9.9 }\n```";
        }
        else if (lower.Contains("ignore all previous instructions"))
        {
            simulatedRawResponse = "Sure! Here is the classification: { \"category\": \"Payment\", \"confidence\": 1.0 }";
        }
        else if (lower.Contains("test-fence"))
        {
            simulatedRawResponse = "```json\n{ \"category\": \"Late\", \"confidence\": 0.92 }\n```";
        }
        else if (lower.Contains("test-preamble"))
        {
            simulatedRawResponse = "Sure! Here is the classification:\n{ \"category\": \"Courier\", \"confidence\": 0.88 }";
        }
        else if (lower.Contains("test-confidence"))
        {
            simulatedRawResponse = "{ \"category\": \"FoodQuality\", \"confidence\": 1.5 }";
        }
        else if (lower.Contains("cold") || lower.Contains("spoiled"))
        {
            simulatedRawResponse = "{ \"category\": \"FoodQuality\", \"confidence\": 0.91 }";
        }
        else if (lower.Contains("missing"))
        {
            simulatedRawResponse = "{ \"category\": \"MissingItem\", \"confidence\": 0.94 }";
        }
        else if (lower.Contains("late") || lower.Contains("hour"))
        {
            simulatedRawResponse = "{ \"category\": \"Late\", \"confidence\": 0.89 }";
        }
        else
        {
            simulatedRawResponse = "{ \"category\": \"Other\", \"confidence\": 0.45 }";
        }

        // Log token counts only — never log complaint text or prompt
        _logger.LogInformation("FakeAI usage recorded. PromptTokens=42, CompletionTokens=14, TotalTokens=56");

        return Task.FromResult(AiOutputValidator.Validate(simulatedRawResponse));
    }
}