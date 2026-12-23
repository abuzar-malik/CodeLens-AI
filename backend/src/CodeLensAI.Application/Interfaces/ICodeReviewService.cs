using CodeLensAI.Application.Models;

namespace CodeLensAI.Application.Interfaces;

public interface ICodeReviewService
{
    Task<ReviewReportModel> SubmitReviewAsync(SubmitReviewCommand command, CancellationToken cancellationToken = default);
    Task<ReviewReportModel?> GetReviewByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedReviewsModel> GetReviewsAsync(int page = 1, int pageSize = 20, string? languageKey = null, string? search = null, CancellationToken cancellationToken = default);
    Task<bool> DeleteReviewAsync(Guid id, CancellationToken cancellationToken = default);
}
