using System.ComponentModel.DataAnnotations;

namespace CodeLensAI.Api.DTOs;

public sealed class CreateReviewRequestDto
{
    [Required]
    [MaxLength(50)]
    public string LanguageKey { get; set; } = "java";

    [MaxLength(255)]
    public string? FileName { get; set; }

    [Required]
    public string SourceCode { get; set; } = string.Empty;
}

public sealed record LanguageDto(
    string Key,
    string DisplayName,
    string FileExtension,
    bool IsEnabled,
    int Phase,
    string Description,
    string? SampleCode);

public sealed record ReviewIssueDto(
    Guid Id,
    string RuleId,
    string SourceTool,
    string Category,
    string Severity,
    string Title,
    string Message,
    string Explanation,
    string FixSuggestion,
    string ImprovedCodeExample,
    int LineStart,
    int LineEnd,
    int? ColumnStart,
    int? ColumnEnd,
    string? CodeSnippet);

public sealed record ReviewReportResponseDto(
    Guid Id,
    string LanguageKey,
    string FileName,
    string SourceCode,
    string SourceCodeHash,
    string Summary,
    int OverallScore,
    string Status,
    string? AiModelUsed,
    IReadOnlyList<string> Warnings,
    IReadOnlyList<ReviewIssueDto> Issues,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public sealed record ReviewSummaryDto(
    Guid Id,
    string LanguageKey,
    string FileName,
    string Summary,
    int OverallScore,
    string Status,
    int IssueCount,
    int CriticalCount,
    int HighCount,
    DateTime CreatedAt);

public sealed record PagedReviewsResponseDto(
    IReadOnlyList<ReviewSummaryDto> Items,
    int TotalCount,
    int Page,
    int PageSize);
