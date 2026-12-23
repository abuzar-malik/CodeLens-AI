using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using CodeLensAI.Application.Interfaces;
using CodeLensAI.Application.Models;
using CodeLensAI.Domain.Enums;
using CodeLensAI.Infrastructure.AI.Schemas;
using Microsoft.Extensions.Logging;

namespace CodeLensAI.Infrastructure.AI.OpenAI;

public sealed class OpenAiResponsesClient : IAiReviewClient
{
    private readonly HttpClient _httpClient;
    private readonly OpenAiOptions _options;
    private readonly ILogger<OpenAiResponsesClient> _logger;

    public OpenAiResponsesClient(
        HttpClient httpClient,
        OpenAiOptions options,
        ILogger<OpenAiResponsesClient> logger)
    {
        _httpClient = httpClient;
        _options = options;
        _logger = logger;
    }

    public async Task<AiReviewEnrichmentResult> EnrichReviewAsync(
        string languageKey,
        string fileName,
        string sourceCode,
        IReadOnlyList<UnifiedIssueModel> staticIssues,
        CancellationToken cancellationToken = default)
    {
        if (IsApiKeyUnconfigured(_options.ApiKey))
        {
            return BuildFallbackResult(
                languageKey,
                fileName,
                staticIssues,
                "OPENAI_API_KEY is not configured. Displaying deterministic rule-based explanations and fix examples instead of live AI enrichment.");
        }

        try
        {
            var payload = BuildRequestPayload(languageKey, fileName, sourceCode, staticIssues);
            var jsonBody = JsonSerializer.Serialize(payload);

            var endpoint = $"{_options.BaseUrl.TrimEnd('/')}/responses";
            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("OpenAI Responses API returned status {StatusCode}: {Body}", response.StatusCode, responseBody);
                return BuildFallbackResult(
                    languageKey,
                    fileName,
                    staticIssues,
                    $"OpenAI API call failed (HTTP {(int)response.StatusCode}); deterministic rule-based explanations were used.");
            }

            var structured = ExtractStructuredPayload(responseBody);
            if (structured is null)
            {
                return BuildFallbackResult(
                    languageKey,
                    fileName,
                    staticIssues,
                    "OpenAI response did not contain valid structured JSON; deterministic rule-based explanations were used.");
            }

            return new AiReviewEnrichmentResult
            {
                Summary = structured.Summary,
                OverallScore = Math.Clamp(structured.OverallScore, 0, 100),
                ModelUsed = _options.Model,
                UsedFallback = false,
                Enrichments = structured.Issues.Select(i => new AiIssueEnrichment
                {
                    IssueKey = i.IssueKey,
                    Title = i.Title,
                    Explanation = i.Explanation,
                    FixSuggestion = i.FixSuggestion,
                    ImprovedCodeExample = i.ImprovedCodeExample
                }).ToList()
            };
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "OpenAI Responses API request failed; falling back to deterministic explanations.");
            return BuildFallbackResult(
                languageKey,
                fileName,
                staticIssues,
                "Unable to reach OpenAI Responses API; deterministic rule-based explanations were used.");
        }
    }

    public static AiStructuredResponsePayload? ExtractStructuredPayload(string responseJson)
    {
        if (string.IsNullOrWhiteSpace(responseJson))
        {
            return null;
        }

        using var doc = JsonDocument.Parse(responseJson);
        string? outputText = null;

        if (doc.RootElement.TryGetProperty("output_text", out var directText) &&
            directText.ValueKind == JsonValueKind.String)
        {
            outputText = directText.GetString();
        }
        else if (doc.RootElement.TryGetProperty("output", out var outputArray) &&
                 outputArray.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in outputArray.EnumerateArray())
            {
                if (!item.TryGetProperty("content", out var contentArray) || contentArray.ValueKind != JsonValueKind.Array)
                {
                    continue;
                }

                foreach (var contentItem in contentArray.EnumerateArray())
                {
                    if (contentItem.TryGetProperty("text", out var textProp) &&
                        textProp.ValueKind == JsonValueKind.String)
                    {
                        outputText = textProp.GetString();
                        break;
                    }
                }

                if (!string.IsNullOrWhiteSpace(outputText))
                {
                    break;
                }
            }
        }

        if (string.IsNullOrWhiteSpace(outputText))
        {
            return null;
        }

        return JsonSerializer.Deserialize<AiStructuredResponsePayload>(outputText);
    }

    private object BuildRequestPayload(
        string languageKey,
        string fileName,
        string sourceCode,
        IReadOnlyList<UnifiedIssueModel> staticIssues)
    {
        var indexedIssues = staticIssues.Select((issue, index) => new
        {
            issueKey = $"{issue.RuleId}:{issue.LineStart}:{index}",
            issue.RuleId,
            issue.SourceTool,
            category = issue.Category.ToString(),
            severity = issue.Severity.ToString(),
            issue.Title,
            issue.Message,
            issue.LineStart,
            issue.LineEnd,
            issue.CodeSnippet
        });

        var userPrompt = new StringBuilder();
        userPrompt.AppendLine($"Language: {languageKey}");
        userPrompt.AppendLine($"File: {fileName}");
        userPrompt.AppendLine();
        userPrompt.AppendLine("Static Analysis Findings (JSON):");
        userPrompt.AppendLine(JsonSerializer.Serialize(indexedIssues));
        userPrompt.AppendLine();
        userPrompt.AppendLine("Source Code (for non-executing review context only):");
        userPrompt.AppendLine("```" + languageKey);
        userPrompt.AppendLine(sourceCode);
        userPrompt.AppendLine("```");

        return new
        {
            model = _options.Model,
            input = new object[]
            {
                new
                {
                    role = "system",
                    content = "You are CodeLens-AI, a senior code reviewer. Never claim code was executed. Return structured JSON strictly matching the schema. For each static analysis finding, match its exact issueKey and write a clear developer-friendly explanation, concrete fixSuggestion, and an improvedCodeExample."
                },
                new
                {
                    role = "user",
                    content = userPrompt.ToString()
                }
            },
            text = new
            {
                format = new
                {
                    type = "json_schema",
                    name = OpenAiReviewJsonSchema.SchemaName,
                    strict = true,
                    schema = OpenAiReviewJsonSchema.BuildSchemaObject()
                }
            }
        };
    }

    public static AiReviewEnrichmentResult BuildFallbackResult(
        string languageKey,
        string fileName,
        IReadOnlyList<UnifiedIssueModel> staticIssues,
        string warning)
    {
        var score = ComputeScore(staticIssues);
        var summary = staticIssues.Count == 0
            ? $"Static analysis completed on {fileName} ({languageKey}) with 0 findings. No obvious security or quality anti-patterns were detected by the active rules."
            : $"Static analysis detected {staticIssues.Count} finding(s) in {fileName} ({languageKey}): " +
              $"{staticIssues.Count(i => i.Severity == IssueSeverity.Critical)} critical, " +
              $"{staticIssues.Count(i => i.Severity == IssueSeverity.High)} high, " +
              $"{staticIssues.Count(i => i.Severity == IssueSeverity.Medium)} medium, and " +
              $"{staticIssues.Count(i => i.Severity <= IssueSeverity.Low)} low/info. " +
              "Prioritize resolving critical and high security/correctness issues first.";

        var enrichments = staticIssues.Select((issue, index) => new AiIssueEnrichment
        {
            IssueKey = $"{issue.RuleId}:{issue.LineStart}:{index}",
            Title = issue.Title,
            Explanation = string.IsNullOrWhiteSpace(issue.Explanation) ? issue.Message : issue.Explanation,
            FixSuggestion = string.IsNullOrWhiteSpace(issue.FixSuggestion)
                ? "Refactor this section using safe standard library patterns."
                : issue.FixSuggestion,
            ImprovedCodeExample = issue.ImprovedCodeExample
        }).ToList();

        return new AiReviewEnrichmentResult
        {
            Summary = summary,
            OverallScore = score,
            ModelUsed = "rule-based-fallback",
            UsedFallback = true,
            Warning = warning,
            Enrichments = enrichments
        };
    }

    public static int ComputeScore(IReadOnlyList<UnifiedIssueModel> issues)
    {
        var penalty = issues.Sum(i => i.Severity switch
        {
            IssueSeverity.Critical => 22,
            IssueSeverity.High => 14,
            IssueSeverity.Medium => 7,
            IssueSeverity.Low => 3,
            _ => 1
        });

        return Math.Clamp(100 - penalty, 10, 100);
    }

    private static bool IsApiKeyUnconfigured(string? apiKey)
    {
        return string.IsNullOrWhiteSpace(apiKey)
            || apiKey.Contains("your-openai-api-key", StringComparison.OrdinalIgnoreCase);
    }
}
