using CodeLensAI.Domain.Entities;

namespace CodeLensAI.Application.Interfaces;

public interface ILanguageRepository
{
    Task<IReadOnlyList<SupportedLanguage>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<SupportedLanguage?> GetByKeyAsync(string key, CancellationToken cancellationToken = default);
}
