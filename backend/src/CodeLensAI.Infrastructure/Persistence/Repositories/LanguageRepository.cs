using CodeLensAI.Application.Interfaces;
using CodeLensAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeLensAI.Infrastructure.Persistence.Repositories;

public class LanguageRepository : ILanguageRepository
{
    private readonly CodeLensDbContext _dbContext;

    public LanguageRepository(CodeLensDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<SupportedLanguage>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SupportedLanguages
            .AsNoTracking()
            .OrderByDescending(x => x.IsEnabled)
            .ThenBy(x => x.Phase)
            .ThenBy(x => x.DisplayName)
            .ToListAsync(cancellationToken);
    }

    public async Task<SupportedLanguage?> GetByKeyAsync(string key, CancellationToken cancellationToken = default)
    {
        var normalized = key.Trim().ToLowerInvariant();
        return await _dbContext.SupportedLanguages
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Key == normalized, cancellationToken);
    }
}
