using CodeLensAI.Domain.Enums;

namespace CodeLensAI.Domain.Entities;

public class CodeReview
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string LanguageKey { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string SourceCode { get; set; } = string.Empty;
    public string SourceCodeHash { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public int OverallScore { get; set; } = 100;
    public ReviewStatus Status { get; set; } = ReviewStatus.Completed;
    public string WarningsJson { get; set; } = "[]";
    public string? AiModelUsed { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ReviewIssue> Issues { get; set; } = new List<ReviewIssue>();
}
