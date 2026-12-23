using System.Text.Json;
using CodeLensAI.Analyzers.Abstractions;
using CodeLensAI.Domain.Enums;

namespace CodeLensAI.Analyzers.Common;

public static class SarifParser
{
    public static IReadOnlyList<RawStaticIssue> Parse(string sarifJson, string sourceCode, string defaultToolName = "SARIF")
    {
        if (string.IsNullOrWhiteSpace(sarifJson))
        {
            return [];
        }

        using var doc = JsonDocument.Parse(sarifJson);
        if (!doc.RootElement.TryGetProperty("runs", out var runs) || runs.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        var issues = new List<RawStaticIssue>();
        foreach (var run in runs.EnumerateArray())
        {
            var toolName = defaultToolName;
            if (run.TryGetProperty("tool", out var toolProp) &&
                toolProp.TryGetProperty("driver", out var driverProp) &&
                driverProp.TryGetProperty("name", out var nameProp) &&
                nameProp.ValueKind == JsonValueKind.String)
            {
                toolName = nameProp.GetString() ?? defaultToolName;
            }

            if (!run.TryGetProperty("results", out var results) || results.ValueKind != JsonValueKind.Array)
            {
                continue;
            }

            foreach (var result in results.EnumerateArray())
            {
                var ruleId = result.TryGetProperty("ruleId", out var ruleProp)
                    ? ruleProp.GetString() ?? "sarif-rule"
                    : "sarif-rule";

                var message = "Static analysis finding.";
                if (result.TryGetProperty("message", out var msgProp) &&
                    msgProp.TryGetProperty("text", out var textProp) &&
                    textProp.ValueKind == JsonValueKind.String)
                {
                    message = textProp.GetString() ?? message;
                }

                var level = result.TryGetProperty("level", out var levelProp) ? levelProp.GetString() : null;
                var severity = MapSarifLevel(level);

                var lineStart = 1;
                var lineEnd = 1;
                int? colStart = null;
                int? colEnd = null;

                if (result.TryGetProperty("locations", out var locations) &&
                    locations.ValueKind == JsonValueKind.Array &&
                    locations.GetArrayLength() > 0)
                {
                    var firstLoc = locations[0];
                    if (firstLoc.TryGetProperty("physicalLocation", out var physLoc) &&
                        physLoc.TryGetProperty("region", out var region))
                    {
                        if (region.TryGetProperty("startLine", out var sl) && sl.TryGetInt32(out var slVal))
                        {
                            lineStart = Math.Max(1, slVal);
                        }

                        if (region.TryGetProperty("endLine", out var el) && el.TryGetInt32(out var elVal))
                        {
                            lineEnd = Math.Max(lineStart, elVal);
                        }
                        else
                        {
                            lineEnd = lineStart;
                        }

                        if (region.TryGetProperty("startColumn", out var sc) && sc.TryGetInt32(out var scVal))
                        {
                            colStart = scVal;
                        }

                        if (region.TryGetProperty("endColumn", out var ec) && ec.TryGetInt32(out var ecVal))
                        {
                            colEnd = ecVal;
                        }
                    }
                }

                issues.Add(new RawStaticIssue
                {
                    RuleId = ruleId,
                    SourceTool = toolName,
                    Category = ruleId.Contains("sec", StringComparison.OrdinalIgnoreCase)
                        ? IssueCategory.Security
                        : IssueCategory.BestPractice,
                    Severity = severity,
                    Title = ruleId,
                    Message = message,
                    LineStart = lineStart,
                    LineEnd = lineEnd,
                    ColumnStart = colStart,
                    ColumnEnd = colEnd,
                    CodeSnippet = SourceSnippetHelper.ExtractLines(sourceCode, lineStart, lineEnd)
                });
            }
        }

        return issues;
    }

    private static IssueSeverity MapSarifLevel(string? level) => level?.ToLowerInvariant() switch
    {
        "error" => IssueSeverity.High,
        "warning" => IssueSeverity.Medium,
        "note" => IssueSeverity.Low,
        _ => IssueSeverity.Info
    };
}
