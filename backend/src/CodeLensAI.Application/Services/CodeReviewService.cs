using System.Text.Json;
using CodeLensAI.Application.Exceptions;
using CodeLensAI.Application.Interfaces;
using CodeLensAI.Application.Models;
using CodeLensAI.Domain.Entities;
using CodeLensAI.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace CodeLensAI.Application.Services;

public sealed class CodeReviewService : ICodeReviewService
{
    private readonly ILanguageRepository _languageRepository;
    private readonly IReviewRepository _reviewRepository;
    private readonly IStaticAnalysisOrchestrator _staticAnalysisOrchestrator;
    private readonly IAiReviewClient _aiReviewClient;
    private readonly InputValidationService _validationService;
    private readonly ILogger<CodeReviewService> _logger;

    public CodeReviewService(
        ILanguageRepository languageRepository,
        IReviewRepository reviewRepository,
        IStaticAnalysisOrchestrator staticAnalysisOrchestrator,
        IAiReviewClient aiReviewClient,
        InputValidationService validationService,
        ILogger<CodeReviewService> logger)
    {
        _languageRepository = languageRepository;
        _reviewRepository = reviewRepository;
        _staticAnalysisOrchestrator = staticAnalysisOrchestrator;
        _aiReviewClient = aiReviewClient;
        _validationService = validationService;
        _logger = logger;
    }

    public async Task<ReviewReportModel> SubmitReviewAsync(
        SubmitReviewCommand command,
        CancellationToken cancellationToken = default)
    {
        var normalizedKey = command.LanguageKey?.Trim().ToLowerInvariant() ?? string.Empty;
        var language = await _languageRepository.GetByKeyAsync(normalizedKey, cancellationToken);

        if (language is null || !language.IsEnabled || !_staticAnalysisOrchestrator.IsLanguageSupported(normalizedKey))
        {
            throw new UnsupportedLanguageException(normalizedKey);
        }

        var validation = _validationService.ValidateSubmission(
            normalizedKey,
            command.SourceCode ?? string.Empty,
            command.FileName,
            language.FileExtension);

        if (!validation.IsValid)
        {
            throw new RequestValidationException("Submitted review payload failed validation.", validation.Errors);
        }

        var warnings = new List<string>(validation.SecurityWarnings);

        var staticOutput = await _staticAnalysisOrchestrator.AnalyzeAsync(
            normalizedKey,
            validation.SanitizedFileName,
            command.SourceCode!,
            cancellationToken);

        warnings.AddRange(staticOutput.Warnings);

        var aiResult = await _aiReviewClient.EnrichReviewAsync(
            normalizedKey,
            validation.SanitizedFileName,
            command.SourceCode!,
            staticOutput.Issues,
            cancellationToken);

        if (!string.IsNullOrWhiteSpace(aiResult.Warning))
        {
            warnings.Add(aiResult.Warning);
        }

        var enrichmentByKey = aiResult.Enrichments
            .Where(e => !string.IsNullOrWhiteSpace(e.IssueKey))
            .ToDictionary(e => e.IssueKey, StringComparer.OrdinalIgnoreCase);

        var reviewId = Guid.NewGuid();
        var reviewIssues = new List<ReviewIssue>();

        for (var i = 0; i < staticOutput.Issues.Count; i++)
        {
            var issue = staticOutput.Issues[i];
            var issueKey = $"{issue.RuleId}:{issue.LineStart}:{i}";
            enrichmentByKey.TryGetValue(issueKey, out var enriched);

            reviewIssues.Add(new ReviewIssue
            {
                Id = Guid.NewGuid(),
                CodeReviewId = reviewId,
                RuleId = issue.RuleId,
                SourceTool = issue.SourceTool,
                Category = issue.Category,
                Severity = issue.Severity,
                Title = !string.IsNullOrWhiteSpace(enriched?.Title) ? enriched.Title : issue.Title,
                Message = issue.Message,
                Explanation = !string.IsNullOrWhiteSpace(enriched?.Explanation) ? enriched.Explanation : issue.Explanation,
                FixSuggestion = !string.IsNullOrWhiteSpace(enriched?.FixSuggestion) ? enriched.FixSuggestion : issue.FixSuggestion,
                ImprovedCodeExample = !string.IsNullOrWhiteSpace(enriched?.ImprovedCodeExample)
                    ? enriched.ImprovedCodeExample
                    : issue.ImprovedCodeExample,
                LineStart = issue.LineStart,
                LineEnd = issue.LineEnd,
                ColumnStart = issue.ColumnStart,
                ColumnEnd = issue.ColumnEnd,
                CodeSnippet = issue.CodeSnippet
            });
        }

        var distinctWarnings = warnings
            .Where(w => !string.IsNullOrWhiteSpace(w))
            .Distinct(StringComparer.Ordinal)
            .ToList();

        var now = DateTime.UtcNow;
        var entity = new CodeReview
        {
            Id = reviewId,
            LanguageKey = normalizedKey,
            FileName = validation.SanitizedFileName,
            SourceCode = command.SourceCode!,
            SourceCodeHash = InputValidationService.ComputeSha256(command.SourceCode!),
            Summary = aiResult.Summary,
            OverallScore = Math.Clamp(aiResult.OverallScore, 0, 100),
            Status = distinctWarnings.Count > 0 ? ReviewStatus.CompletedWithWarnings : ReviewStatus.Completed,
            WarningsJson = JsonSerializer.Serialize(distinctWarnings),
            AiModelUsed = aiResult.ModelUsed,
            CreatedAt = now,
            UpdatedAt = now,
            Issues = reviewIssues
        };

        await _reviewRepository.AddAsync(entity, cancellationToken);
        _logger.LogInformation(
            "Saved code review {ReviewId} for {Language} ({FileName}) with {IssueCount} issues.",
            entity.Id,
            entity.LanguageKey,
            entity.FileName,
            entity.Issues.Count);

        return MapToReportModel(entity, distinctWarnings);
    }

    public async Task<ReviewReportModel?> GetReviewByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _reviewRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        var warnings = DeserializeWarnings(entity.WarningsJson);
        return MapToReportModel(entity, warnings);
    }

    public async Task<PagedReviewsModel> GetReviewsAsync(
        int page = 1,
        int pageSize = 20,
        string? languageKey = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var safePage = Math.Max(1, page);
        var safePageSize = Math.Clamp(pageSize, 1, 100);

        var (items, totalCount) = await _reviewRepository.GetPagedAsync(
            safePage,
            safePageSize,
            languageKey,
            search,
            cancellationToken);

        var summaries = items.Select(r => new ReviewSummaryModel(
            r.Id,
            r.LanguageKey,
            r.FileName,
            r.Summary,
            r.OverallScore,
            r.Status,
            r.Issues.Count,
            r.Issues.Count(i => i.Severity == IssueSeverity.Critical),
            r.Issues.Count(i => i.Severity == IssueSeverity.High),
            r.CreatedAt)).ToList();

        return new PagedReviewsModel(summaries, totalCount, safePage, safePageSize);
    }

    public Task<bool> DeleteReviewAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _reviewRepository.DeleteAsync(id, cancellationToken);
    }

    private static IReadOnlyList<string> DeserializeWarnings(string warningsJson)
    {
        if (string.IsNullOrWhiteSpace(warningsJson))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<string>>(warningsJson) ?? [];
        }
        catch
        {
            return [];
        }
    }

    private static ReviewReportModel MapToReportModel(CodeReview entity, IReadOnlyList<string> warnings)
    {
        return new ReviewReportModel
        {
            Id = entity.Id,
            LanguageKey = entity.LanguageKey,
            FileName = entity.FileName,
            SourceCode = entity.SourceCode,
            SourceCodeHash = entity.SourceCodeHash,
            Summary = entity.Summary,
            OverallScore = entity.OverallScore,
            Status = entity.Status,
            AiModelUsed = entity.AiModelUsed,
            Warnings = warnings,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            Issues = entity.Issues
                .OrderByDescending(i => i.Severity)
                .ThenBy(i => i.LineStart)
                .Select(i => new UnifiedIssueModel
                {
                    Id = i.Id,
                    RuleId = i.RuleId,
                    SourceTool = i.SourceTool,
                    Category = i.Category,
                    Severity = i.Severity,
                    Title = i.Title,
                    Message = i.Message,
                    Explanation = i.Explanation,
                    FixSuggestion = i.FixSuggestion,
                    ImprovedCodeExample = i.ImprovedCodeExample,
                    LineStart = i.LineStart,
                    LineEnd = i.LineEnd,
                    ColumnStart = i.ColumnStart,
                    ColumnEnd = i.ColumnEnd,
                    CodeSnippet = i.CodeSnippet
                })
                .ToList()
        };
    }
}
