using CodeLensAI.Application.Models;

namespace CodeLensAI.Application.Interfaces;

public sealed record StaticAnalysisOutput(
    bool IsLanguageSupported,
    IReadOnlyList<UnifiedIssueModel> Issues,
    IReadOnlyList<string> Warnings);

public interface IStaticAnalysisOrchestrator
{
    bool IsLanguageSupported(string languageKey);
    Task<StaticAnalysisOutput> AnalyzeAsync(
        string languageKey,
        string fileName,
        string sourceCode,
        CancellationToken cancellationToken = default);
}
