using CodeLensAI.Analyzers.Abstractions;
using CodeLensAI.Analyzers.Common;
using CodeLensAI.Application.Interfaces;
using CodeLensAI.Application.Models;
using Microsoft.Extensions.Logging;

namespace CodeLensAI.Analyzers.Java;

public sealed class JavaPmdAnalyzer : ICodeAnalyzer
{
    private readonly IProcessRunner _processRunner;
    private readonly AnalyzerOptions _options;
    private readonly ILogger<JavaPmdAnalyzer> _logger;

    public JavaPmdAnalyzer(
        IProcessRunner processRunner,
        AnalyzerOptions options,
        ILogger<JavaPmdAnalyzer> logger)
    {
        _processRunner = processRunner;
        _options = options;
        _logger = logger;
    }

    public string LanguageKey => "java";
    public string ToolName => "PMD";

    public async Task<AnalyzerExecutionResult> AnalyzeAsync(AnalyzerContext context, CancellationToken cancellationToken = default)
    {
        var rulesetPath = Path.Combine(context.RulesRootPath, "configs", "java", "pmd-ruleset.xml");
        if (!File.Exists(rulesetPath))
        {
            return new AnalyzerExecutionResult(ToolName, false, [], null);
        }

        var args = new List<string>
        {
            "check",
            "-d", context.WorkingFilePath,
            "-R", rulesetPath,
            "-f", "sarif",
            "--no-cache"
        };

        var runResult = await _processRunner.RunAsync(
            new ProcessRunRequest(
                _options.PmdCliPath,
                args,
                Path.GetDirectoryName(context.WorkingFilePath),
                Math.Clamp(_options.AnalysisTimeoutSeconds, 5, 120)),
            cancellationToken);

        if (!runResult.Started)
        {
            _logger.LogDebug("Optional PMD CLI not available on PATH ({Error}).", runResult.ErrorMessage);
            return new AnalyzerExecutionResult(ToolName, false, [], null);
        }

        if (runResult.TimedOut)
        {
            return new AnalyzerExecutionResult(
                ToolName,
                false,
                [],
                $"PMD analysis timed out after {_options.AnalysisTimeoutSeconds}s.");
        }

        if (string.IsNullOrWhiteSpace(runResult.StandardOutput))
        {
            return new AnalyzerExecutionResult(ToolName, true, []);
        }

        try
        {
            var issues = SarifParser.Parse(runResult.StandardOutput, context.SourceCode, ToolName);
            return new AnalyzerExecutionResult(ToolName, true, issues);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to parse PMD SARIF output.");
            return new AnalyzerExecutionResult(ToolName, false, [], "PMD output could not be parsed as SARIF.");
        }
    }
}
