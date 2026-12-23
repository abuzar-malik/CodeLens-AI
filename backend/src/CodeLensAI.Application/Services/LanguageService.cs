using CodeLensAI.Application.Interfaces;
using CodeLensAI.Application.Models;

namespace CodeLensAI.Application.Services;

public sealed class LanguageService : ILanguageService
{
    private readonly ILanguageRepository _languageRepository;

    public LanguageService(ILanguageRepository languageRepository)
    {
        _languageRepository = languageRepository;
    }

    public async Task<IReadOnlyList<LanguageModel>> GetLanguagesAsync(CancellationToken cancellationToken = default)
    {
        var languages = await _languageRepository.GetAllAsync(cancellationToken);
        return languages
            .Select(x => new LanguageModel(
                x.Key,
                x.DisplayName,
                x.FileExtension,
                x.IsEnabled,
                x.Phase,
                x.Description,
                x.SampleCode))
            .ToList();
    }

    public async Task<LanguageModel?> GetLanguageAsync(string key, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return null;
        }

        var lang = await _languageRepository.GetByKeyAsync(key, cancellationToken);
        return lang is null
            ? null
            : new LanguageModel(
                lang.Key,
                lang.DisplayName,
                lang.FileExtension,
                lang.IsEnabled,
                lang.Phase,
                lang.Description,
                lang.SampleCode);
    }
}
