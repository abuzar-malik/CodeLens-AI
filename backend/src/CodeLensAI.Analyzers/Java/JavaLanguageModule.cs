using CodeLensAI.Analyzers.Abstractions;

namespace CodeLensAI.Analyzers.Java;

public sealed class JavaLanguageModule : ILanguageAnalyzerModule
{
    public JavaLanguageModule(
        JavaHeuristicStaticAnalyzer heuristicAnalyzer,
        JavaSemgrepAnalyzer semgrepAnalyzer,
        JavaPmdAnalyzer pmdAnalyzer)
    {
        Analyzers = [heuristicAnalyzer, semgrepAnalyzer, pmdAnalyzer];
    }

    public string LanguageKey => "java";
    public IReadOnlyList<ICodeAnalyzer> Analyzers { get; }
}
