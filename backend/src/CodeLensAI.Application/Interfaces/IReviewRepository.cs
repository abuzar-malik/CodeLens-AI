using CodeLensAI.Domain.Entities;

namespace CodeLensAI.Application.Interfaces;

public interface IReviewRepository
{
    Task<CodeReview> AddAsync(CodeReview review, CancellationToken cancellationToken = default);
    Task<CodeReview?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<CodeReview> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? languageKey = null,
        string? search = null,
        CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
