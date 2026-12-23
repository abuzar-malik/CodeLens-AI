using CodeLensAI.Domain.Enums;

namespace CodeLensAI.Application.Models;

public sealed class ReviewReportModel
{
    public Guid Id { get; set; }
    public string LanguageKey { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string SourceCode { get; set; } = string.Empty;
    public string SourceCodeHash { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public int OverallScore { get; set; }
    public ReviewStatus Status { get; set; }
    public string? AiModelUsed { get; set; }
    public IReadOnlyList<string> Warnings { get; set; } = [];
    public IReadOnlyList<UnifiedIssueModel> Issues { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public sealed record ReviewSummaryModel(
    Guid Id,
    string LanguageKey,
    string FileName,
    string Summary,
    int OverallScore,
    ReviewStatus Status,
    int IssueCount,
    int CriticalCount,
    int HighCount,
    DateTime CreatedAt);

public sealed record PagedReviewsModel(
    IReadOnlyList<ReviewSummaryModel> Items,
    int TotalCount,
    int Page,
    int PageSize);
