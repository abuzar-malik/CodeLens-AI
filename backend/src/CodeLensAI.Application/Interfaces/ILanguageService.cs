using CodeLensAI.Application.Models;

namespace CodeLensAI.Application.Interfaces;

public interface ILanguageService
{
    Task<IReadOnlyList<LanguageModel>> GetLanguagesAsync(CancellationToken cancellationToken = default);
    Task<LanguageModel?> GetLanguageAsync(string key, CancellationToken cancellationToken = default);
}
