using CodeLensAI.Domain.Enums;

namespace CodeLensAI.Analyzers.Abstractions;

public sealed record AnalyzerContext(
    string LanguageKey,
    string FileName,
    string SourceCode,
    string WorkingFilePath,
    string RulesRootPath);

public sealed class RawStaticIssue
{
    public string RuleId { get; set; } = string.Empty;
    public string SourceTool { get; set; } = string.Empty;
    public IssueCategory Category { get; set; } = IssueCategory.BestPractice;
    public IssueSeverity Severity { get; set; } = IssueSeverity.Medium;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int LineStart { get; set; } = 1;
    public int LineEnd { get; set; } = 1;
    public int? ColumnStart { get; set; }
    public int? ColumnEnd { get; set; }
    public string? CodeSnippet { get; set; }
    public string? DefaultExplanation { get; set; }
    public string? DefaultFixSuggestion { get; set; }
    public string? DefaultImprovedExample { get; set; }
}

public sealed record AnalyzerExecutionResult(
    string ToolName,
    bool Succeeded,
    IReadOnlyList<RawStaticIssue> Issues,
    string? Warning = null);

public interface ICodeAnalyzer
{
    string LanguageKey { get; }
    string ToolName { get; }
    Task<AnalyzerExecutionResult> AnalyzeAsync(AnalyzerContext context, CancellationToken cancellationToken = default);
}

public interface ILanguageAnalyzerModule
{
    string LanguageKey { get; }
    IReadOnlyList<ICodeAnalyzer> Analyzers { get; }
}

public interface IAnalyzerRegistry
{
    bool IsLanguageSupported(string languageKey);
    IReadOnlyList<ICodeAnalyzer> GetAnalyzers(string languageKey);
    IReadOnlyCollection<string> GetSupportedLanguageKeys();
}
