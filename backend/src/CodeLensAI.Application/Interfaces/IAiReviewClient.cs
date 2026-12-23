using CodeLensAI.Application.Models;

namespace CodeLensAI.Application.Interfaces;

public interface IAiReviewClient
{
    Task<AiReviewEnrichmentResult> EnrichReviewAsync(
        string languageKey,
        string fileName,
        string sourceCode,
        IReadOnlyList<UnifiedIssueModel> staticIssues,
        CancellationToken cancellationToken = default);
}
