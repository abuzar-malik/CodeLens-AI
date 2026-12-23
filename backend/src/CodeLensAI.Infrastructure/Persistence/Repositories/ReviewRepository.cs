using CodeLensAI.Application.Interfaces;
using CodeLensAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeLensAI.Infrastructure.Persistence.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly CodeLensDbContext _dbContext;

    public ReviewRepository(CodeLensDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CodeReview> AddAsync(CodeReview review, CancellationToken cancellationToken = default)
    {
        _dbContext.CodeReviews.Add(review);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return review;
    }

    public async Task<CodeReview?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.CodeReviews
            .AsNoTracking()
            .Include(x => x.Issues)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<(IReadOnlyList<CodeReview> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? languageKey = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.CodeReviews
            .AsNoTracking()
            .Include(x => x.Issues)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(languageKey))
        {
            var normalizedLang = languageKey.Trim().ToLowerInvariant();
            query = query.Where(x => x.LanguageKey == normalizedLang);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.FileName.Contains(term) || x.Summary.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.CodeReviews
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (entity is null)
        {
            return false;
        }

        _dbContext.CodeReviews.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
