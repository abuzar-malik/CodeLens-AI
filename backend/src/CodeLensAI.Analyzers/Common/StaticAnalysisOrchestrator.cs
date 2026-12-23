using CodeLensAI.Analyzers.Abstractions;
using CodeLensAI.Application.Interfaces;
using CodeLensAI.Application.Models;
using Microsoft.Extensions.Logging;

namespace CodeLensAI.Analyzers.Common;

public sealed class StaticAnalysisOrchestrator : IStaticAnalysisOrchestrator
{
    private readonly IAnalyzerRegistry _registry;
    private readonly AnalyzerOptions _options;
    private readonly ILogger<StaticAnalysisOrchestrator> _logger;

    public StaticAnalysisOrchestrator(
        IAnalyzerRegistry registry,
        AnalyzerOptions options,
        ILogger<StaticAnalysisOrchestrator> logger)
    {
        _registry = registry;
        _options = options;
        _logger = logger;
    }

    public bool IsLanguageSupported(string languageKey) => _registry.IsLanguageSupported(languageKey);

    public async Task<StaticAnalysisOutput> AnalyzeAsync(
        string languageKey,
        string fileName,
        string sourceCode,
        CancellationToken cancellationToken = default)
    {
        var analyzers = _registry.GetAnalyzers(languageKey);
        if (analyzers.Count == 0)
        {
            return new StaticAnalysisOutput(false, [], [$"No static analyzers are registered for '{languageKey}'."]);
        }

        var scratchRoot = string.IsNullOrWhiteSpace(_options.ScratchDirectory)
            ? Path.Combine(Path.GetTempPath(), "codelens-ai")
            : _options.ScratchDirectory;

        var sessionDir = Path.Combine(scratchRoot, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(sessionDir);

        var safeName = Path.GetFileName(fileName);
        if (string.IsNullOrWhiteSpace(safeName))
        {
            safeName = $"Snippet.{languageKey}";
        }

        var workingFilePath = Path.Combine(sessionDir, safeName);
        var warnings = new List<string>();
        var rawIssues = new List<RawStaticIssue>();

        try
        {
            await File.WriteAllTextAsync(workingFilePath, sourceCode, cancellationToken);

            var context = new AnalyzerContext(
                languageKey,
                safeName,
                sourceCode,
                workingFilePath,
                _options.RulesRootPath);

            foreach (var analyzer in analyzers)
            {
                try
                {
                    var result = await analyzer.AnalyzeAsync(context, cancellationToken);
                    if (!string.IsNullOrWhiteSpace(result.Warning))
                    {
                        warnings.Add(result.Warning);
                    }

                    if (result.Issues.Count > 0)
                    {
                        rawIssues.AddRange(result.Issues);
                    }
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Analyzer {ToolName} threw an unexpected exception.", analyzer.ToolName);
                    warnings.Add($"Analyzer '{analyzer.ToolName}' failed unexpectedly and was skipped.");
                }
            }
        }
        finally
        {
            TryDeleteDirectory(sessionDir);
        }

        var deduplicated = rawIssues
            .GroupBy(i => (Rule: NormalizeRuleKey(i.RuleId), i.LineStart))
            .Select(g => g.OrderByDescending(x => !string.IsNullOrWhiteSpace(x.DefaultExplanation)).First())
            .Select(i => new UnifiedIssueModel
            {
                Id = Guid.NewGuid(),
                RuleId = i.RuleId,
                SourceTool = i.SourceTool,
                Category = i.Category,
                Severity = i.Severity,
                Title = i.Title,
                Message = i.Message,
                Explanation = i.DefaultExplanation ?? i.Message,
                FixSuggestion = i.DefaultFixSuggestion ?? "Review the flagged code line and apply the recommended safe coding pattern.",
                ImprovedCodeExample = i.DefaultImprovedExample ?? string.Empty,
                LineStart = i.LineStart,
                LineEnd = Math.Max(i.LineStart, i.LineEnd),
                ColumnStart = i.ColumnStart,
                ColumnEnd = i.ColumnEnd,
                CodeSnippet = i.CodeSnippet
            })
            .OrderByDescending(i => i.Severity)
            .ThenBy(i => i.LineStart)
            .ToList();

        return new StaticAnalysisOutput(true, deduplicated, warnings);
    }

    private static string NormalizeRuleKey(string ruleId)
    {
        var segment = ruleId.Split('.').LastOrDefault() ?? ruleId;
        return segment.Trim().ToLowerInvariant();
    }

    private static void TryDeleteDirectory(string path)
    {
        try
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, recursive: true);
            }
        }
        catch
        {
            // Best-effort temp cleanup
        }
    }
}
