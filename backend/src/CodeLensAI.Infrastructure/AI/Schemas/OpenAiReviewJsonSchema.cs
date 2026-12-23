using System.Text.Json;
using System.Text.Json.Serialization;

namespace CodeLensAI.Infrastructure.AI.Schemas;

public static class OpenAiReviewJsonSchema
{
    public const string SchemaName = "codelens_review_report";

    public static object BuildSchemaObject()
    {
        return new
        {
            type = "object",
            additionalProperties = false,
            required = new[] { "summary", "overallScore", "issues" },
            properties = new
            {
                summary = new
                {
                    type = "string",
                    description = "Concise 2-4 sentence developer-friendly overview of code quality, main risks, and strengths."
                },
                overallScore = new
                {
                    type = "integer",
                    minimum = 0,
                    maximum = 100,
                    description = "Overall static code quality score from 0 (worst) to 100 (clean)."
                },
                issues = new
                {
                    type = "array",
                    items = new
                    {
                        type = "object",
                        additionalProperties = false,
                        required = new[] { "issueKey", "title", "explanation", "fixSuggestion", "improvedCodeExample" },
                        properties = new
                        {
                            issueKey = new { type = "string" },
                            title = new { type = "string" },
                            explanation = new { type = "string" },
                            fixSuggestion = new { type = "string" },
                            improvedCodeExample = new { type = "string" }
                        }
                    }
                }
            }
        };
    }

    public static string SerializeSchemaJson()
    {
        return JsonSerializer.Serialize(BuildSchemaObject(), new JsonSerializerOptions { WriteIndented = true });
    }
}

public sealed class AiStructuredResponsePayload
{
    [JsonPropertyName("summary")]
    public string Summary { get; set; } = string.Empty;

    [JsonPropertyName("overallScore")]
    public int OverallScore { get; set; } = 100;

    [JsonPropertyName("issues")]
    public List<AiStructuredIssueItem> Issues { get; set; } = [];
}

public sealed class AiStructuredIssueItem
{
    [JsonPropertyName("issueKey")]
    public string IssueKey { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("explanation")]
    public string Explanation { get; set; } = string.Empty;

    [JsonPropertyName("fixSuggestion")]
    public string FixSuggestion { get; set; } = string.Empty;

    [JsonPropertyName("improvedCodeExample")]
    public string ImprovedCodeExample { get; set; } = string.Empty;
}
