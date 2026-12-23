using CodeLensAI.Domain.Enums;

namespace CodeLensAI.Domain.Entities;

public class ReviewIssue
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CodeReviewId { get; set; }
    public string RuleId { get; set; } = string.Empty;
    public string SourceTool { get; set; } = string.Empty;
    public IssueCategory Category { get; set; } = IssueCategory.BestPractice;
    public IssueSeverity Severity { get; set; } = IssueSeverity.Medium;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Explanation { get; set; } = string.Empty;
    public string FixSuggestion { get; set; } = string.Empty;
    public string ImprovedCodeExample { get; set; } = string.Empty;
    public int LineStart { get; set; }
    public int LineEnd { get; set; }
    public int? ColumnStart { get; set; }
    public int? ColumnEnd { get; set; }
    public string? CodeSnippet { get; set; }

    public CodeReview? CodeReview { get; set; }
}
