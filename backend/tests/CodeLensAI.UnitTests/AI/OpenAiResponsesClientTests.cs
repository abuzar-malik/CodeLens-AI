using CodeLensAI.Application.Models;
using CodeLensAI.Domain.Enums;
using CodeLensAI.Infrastructure.AI.OpenAI;
using CodeLensAI.Infrastructure.AI.Schemas;
using Microsoft.Extensions.Logging.Abstractions;

namespace CodeLensAI.UnitTests.AI;

public class OpenAiResponsesClientTests
{
    [Fact]
    public void SchemaSerializer_IncludesRequiredTopLevelAndIssueFields()
    {
        var json = OpenAiReviewJsonSchema.SerializeSchemaJson();

        Assert.Contains("\"summary\"", json);
        Assert.Contains("\"overallScore\"", json);
        Assert.Contains("\"improvedCodeExample\"", json);
        Assert.Contains("\"additionalProperties\": false", json);
    }

    [Fact]
    public void ExtractStructuredPayload_SupportsResponsesOutputArray()
    {
        const string responseJson = """
            {
              "id": "resp_123",
              "output": [
                {
                  "type": "message",
                  "content": [
                    {
                      "type": "output_text",
                      "text": "{\"summary\":\"Found 1 issue\",\"overallScore\":78,\"issues\":[{\"issueKey\":\"java-sql:5:0\",\"title\":\"SQL Injection\",\"explanation\":\"Concatenation allows injection.\",\"fixSuggestion\":\"Use PreparedStatement.\",\"improvedCodeExample\":\"PreparedStatement ps = ...;\"}]}"
                    }
                  ]
                }
              ]
            }
            """;

        var payload = OpenAiResponsesClient.ExtractStructuredPayload(responseJson);

        Assert.NotNull(payload);
        Assert.Equal("Found 1 issue", payload.Summary);
        Assert.Equal(78, payload.OverallScore);
        var item = Assert.Single(payload.Issues);
        Assert.Equal("java-sql:5:0", item.IssueKey);
    }

    [Fact]
    public async Task EnrichReviewAsync_WhenApiKeyMissing_ReturnsGracefulFallbackWithWarning()
    {
        var client = new OpenAiResponsesClient(
            new HttpClient(),
            new OpenAiOptions { ApiKey = "your-openai-api-key-here", Model = "gpt-4.1-mini" },
            NullLogger<OpenAiResponsesClient>.Instance);

        var issues = new List<UnifiedIssueModel>
        {
            new()
            {
                RuleId = "java-sql-injection-concat",
                SourceTool = "CodeLens.JavaStatic",
                Category = IssueCategory.Security,
                Severity = IssueSeverity.Critical,
                Title = "SQL Injection",
                Message = "Concatenation detected",
                Explanation = "Use bind parameters.",
                FixSuggestion = "Use PreparedStatement.",
                ImprovedCodeExample = "conn.prepareStatement(sql)",
                LineStart = 10,
                LineEnd = 10
            }
        };

        var result = await client.EnrichReviewAsync("java", "UserDao.java", "class UserDao {}", issues);

        Assert.True(result.UsedFallback);
        Assert.NotNull(result.Warning);
        Assert.Single(result.Enrichments);
        Assert.True(result.OverallScore < 100);
    }
}
