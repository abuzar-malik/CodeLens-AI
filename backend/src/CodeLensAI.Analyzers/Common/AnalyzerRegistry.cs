using CodeLensAI.Analyzers.Abstractions;

namespace CodeLensAI.Analyzers.Common;

public sealed class AnalyzerRegistry : IAnalyzerRegistry
{
    private readonly Dictionary<string, IReadOnlyList<ICodeAnalyzer>> _modules;

    public AnalyzerRegistry(IEnumerable<ILanguageAnalyzerModule> modules)
    {
        _modules = new Dictionary<string, IReadOnlyList<ICodeAnalyzer>>(StringComparer.OrdinalIgnoreCase);

        foreach (var module in modules)
        {
            if (string.IsNullOrWhiteSpace(module.LanguageKey))
            {
                continue;
            }

            var key = module.LanguageKey.Trim().ToLowerInvariant();
            if (_modules.TryGetValue(key, out var existing))
            {
                _modules[key] = existing.Concat(module.Analyzers).ToList();
            }
            else
            {
                _modules[key] = module.Analyzers.ToList();
            }
        }
    }

    public bool IsLanguageSupported(string languageKey)
    {
        return !string.IsNullOrWhiteSpace(languageKey)
            && _modules.ContainsKey(languageKey.Trim().ToLowerInvariant());
    }

    public IReadOnlyList<ICodeAnalyzer> GetAnalyzers(string languageKey)
    {
        if (string.IsNullOrWhiteSpace(languageKey))
        {
            return [];
        }

        return _modules.TryGetValue(languageKey.Trim().ToLowerInvariant(), out var analyzers)
            ? analyzers
            : [];
    }

    public IReadOnlyCollection<string> GetSupportedLanguageKeys() => _modules.Keys;
}
