using System.Text.Json;
using CodeLensAI.Analyzers.Abstractions;
using CodeLensAI.Domain.Enums;

namespace CodeLensAI.Analyzers.Common;

public static class SemgrepJsonParser
{
    public static IReadOnlyList<RawStaticIssue> Parse(string jsonOutput, string sourceCode)
    {
        if (string.IsNullOrWhiteSpace(jsonOutput))
        {
            return [];
        }

        using var doc = JsonDocument.Parse(jsonOutput);
        if (!doc.RootElement.TryGetProperty("results", out var results) || results.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        var issues = new List<RawStaticIssue>();
        foreach (var item in results.EnumerateArray())
        {
            var ruleId = item.TryGetProperty("check_id", out var checkIdProp)
                ? checkIdProp.GetString() ?? "semgrep-rule"
                : "semgrep-rule";

            var lineStart = 1;
            var lineEnd = 1;
            int? colStart = null;
            int? colEnd = null;

            if (item.TryGetProperty("start", out var startProp))
            {
                if (startProp.TryGetProperty("line", out var ls) && ls.TryGetInt32(out var lsVal))
                {
                    lineStart = Math.Max(1, lsVal);
                }

                if (startProp.TryGetProperty("col", out var cs) && cs.TryGetInt32(out var csVal))
                {
                    colStart = csVal;
                }
            }

            if (item.TryGetProperty("end", out var endProp))
            {
                if (endProp.TryGetProperty("line", out var le) && le.TryGetInt32(out var leVal))
                {
                    lineEnd = Math.Max(lineStart, leVal);
                }

                if (endProp.TryGetProperty("col", out var ce) && ce.TryGetInt32(out var ceVal))
                {
                    colEnd = ceVal;
                }
            }

            var message = "Static analysis finding reported by Semgrep.";
            var severity = IssueSeverity.Medium;
            var category = IssueCategory.BestPractice;
            string? snippet = null;

            if (item.TryGetProperty("extra", out var extraProp))
            {
                if (extraProp.TryGetProperty("message", out var msgProp) && msgProp.ValueKind == JsonValueKind.String)
                {
                    message = msgProp.GetString() ?? message;
                }

                if (extraProp.TryGetProperty("severity", out var sevProp) && sevProp.ValueKind == JsonValueKind.String)
                {
                    severity = MapSeverity(sevProp.GetString());
                }

                if (extraProp.TryGetProperty("lines", out var linesProp) && linesProp.ValueKind == JsonValueKind.String)
                {
                    snippet = linesProp.GetString();
                }

                if (extraProp.TryGetProperty("metadata", out var metaProp) &&
                    metaProp.TryGetProperty("category", out var catProp) &&
                    catProp.ValueKind == JsonValueKind.String)
                {
                    category = MapCategory(catProp.GetString());
                }
            }

            snippet = string.IsNullOrWhiteSpace(snippet)
                ? SourceSnippetHelper.ExtractLines(sourceCode, lineStart, lineEnd)
                : snippet;

            issues.Add(new RawStaticIssue
            {
                RuleId = ruleId,
                SourceTool = "Semgrep",
                Category = category,
                Severity = severity,
                Title = FormatTitle(ruleId),
                Message = message,
                LineStart = lineStart,
                LineEnd = lineEnd,
                ColumnStart = colStart,
                ColumnEnd = colEnd,
                CodeSnippet = snippet
            });
        }

        return issues;
    }

    private static IssueSeverity MapSeverity(string? semgrepSeverity) => semgrepSeverity?.ToUpperInvariant() switch
    {
        "ERROR" => IssueSeverity.High,
        "CRITICAL" => IssueSeverity.Critical,
        "WARNING" => IssueSeverity.Medium,
        "INFO" => IssueSeverity.Info,
        _ => IssueSeverity.Medium
    };

    private static IssueCategory MapCategory(string? category) => category?.ToLowerInvariant() switch
    {
        "security" => IssueCategory.Security,
        "bug" or "correctness" => IssueCategory.Bug,
        "performance" => IssueCategory.Performance,
        "maintainability" => IssueCategory.Maintainability,
        "style" => IssueCategory.Style,
        _ => IssueCategory.BestPractice
    };

    private static string FormatTitle(string ruleId)
    {
        var shortName = ruleId.Split('.').LastOrDefault() ?? ruleId;
        return string.Join(' ', shortName.Split(['-', '_'], StringSplitOptions.RemoveEmptyEntries)
            .Select(word => char.ToUpperInvariant(word[0]) + word[1..]));
    }
}
