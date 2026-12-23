namespace CodeLensAI.Analyzers.Abstractions;

public sealed class AnalyzerOptions
{
    public string SemgrepCliPath { get; set; } = "semgrep";
    public string PmdCliPath { get; set; } = "pmd";
    public int AnalysisTimeoutSeconds { get; set; } = 30;
    public string RulesRootPath { get; set; } = string.Empty;
    public string ScratchDirectory { get; set; } = string.Empty;
}
