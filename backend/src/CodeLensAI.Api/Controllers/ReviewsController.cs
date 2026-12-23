using CodeLensAI.Api.DTOs;
using CodeLensAI.Application.Interfaces;
using CodeLensAI.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeLensAI.Api.Controllers;

[ApiController]
[Route("api/reviews")]
public sealed class ReviewsController : ControllerBase
{
    private readonly ICodeReviewService _codeReviewService;

    public ReviewsController(ICodeReviewService codeReviewService)
    {
        _codeReviewService = codeReviewService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ReviewReportResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReviewReportResponseDto>> CreateReview(
        [FromBody] CreateReviewRequestDto request,
        CancellationToken cancellationToken)
    {
        var report = await _codeReviewService.SubmitReviewAsync(
            new SubmitReviewCommand(request.LanguageKey, request.SourceCode, request.FileName),
            cancellationToken);

        var dto = MapToDto(report);
        return CreatedAtAction(nameof(GetReviewById), new { id = dto.Id }, dto);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedReviewsResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedReviewsResponseDto>> GetReviews(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? languageKey = null,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _codeReviewService.GetReviewsAsync(page, pageSize, languageKey, search, cancellationToken);
        var dto = new PagedReviewsResponseDto(
            result.Items.Select(x => new ReviewSummaryDto(
                x.Id,
                x.LanguageKey,
                x.FileName,
                x.Summary,
                x.OverallScore,
                x.Status.ToString(),
                x.IssueCount,
                x.CriticalCount,
                x.HighCount,
                x.CreatedAt)).ToList(),
            result.TotalCount,
            result.Page,
            result.PageSize);

        return Ok(dto);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ReviewReportResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReviewReportResponseDto>> GetReviewById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var report = await _codeReviewService.GetReviewByIdAsync(id, cancellationToken);
        if (report is null)
        {
            return NotFound();
        }

        return Ok(MapToDto(report));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteReview(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await _codeReviewService.DeleteReviewAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    private static ReviewReportResponseDto MapToDto(ReviewReportModel report)
    {
        return new ReviewReportResponseDto(
            report.Id,
            report.LanguageKey,
            report.FileName,
            report.SourceCode,
            report.SourceCodeHash,
            report.Summary,
            report.OverallScore,
            report.Status.ToString(),
            report.AiModelUsed,
            report.Warnings,
            report.Issues.Select(i => new ReviewIssueDto(
                i.Id,
                i.RuleId,
                i.SourceTool,
                i.Category.ToString(),
                i.Severity.ToString(),
                i.Title,
                i.Message,
                i.Explanation,
                i.FixSuggestion,
                i.ImprovedCodeExample,
                i.LineStart,
                i.LineEnd,
                i.ColumnStart,
                i.ColumnEnd,
                i.CodeSnippet)).ToList(),
            report.CreatedAt,
            report.UpdatedAt);
    }
}
