namespace CodeLensAI.Application.Models;

public sealed class AiReviewEnrichmentResult
{
    public string Summary { get; set; } = string.Empty;
    public int OverallScore { get; set; } = 100;
    public string? ModelUsed { get; set; }
    public bool UsedFallback { get; set; }
    public string? Warning { get; set; }
    public IReadOnlyList<AiIssueEnrichment> Enrichments { get; set; } = [];
}

public sealed class AiIssueEnrichment
{
    public string IssueKey { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Explanation { get; set; } = string.Empty;
    public string FixSuggestion { get; set; } = string.Empty;
    public string ImprovedCodeExample { get; set; } = string.Empty;
}
