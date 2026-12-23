using CodeLensAI.Analyzers.Abstractions;
using CodeLensAI.Analyzers.Common;
using CodeLensAI.Application.Interfaces;
using CodeLensAI.Application.Models;
using Microsoft.Extensions.Logging;

namespace CodeLensAI.Analyzers.Java;

public sealed class JavaSemgrepAnalyzer : ICodeAnalyzer
{
    private readonly IProcessRunner _processRunner;
    private readonly AnalyzerOptions _options;
    private readonly ILogger<JavaSemgrepAnalyzer> _logger;

    public JavaSemgrepAnalyzer(
        IProcessRunner processRunner,
        AnalyzerOptions options,
        ILogger<JavaSemgrepAnalyzer> logger)
    {
        _processRunner = processRunner;
        _options = options;
        _logger = logger;
    }

    public string LanguageKey => "java";
    public string ToolName => "Semgrep";

    public async Task<AnalyzerExecutionResult> AnalyzeAsync(AnalyzerContext context, CancellationToken cancellationToken = default)
    {
        var args = new List<string> { "scan", "--json", "--quiet" };

        var commonRules = Path.Combine(context.RulesRootPath, "semgrep", "common");
        var javaRules = Path.Combine(context.RulesRootPath, "semgrep", "java");

        if (Directory.Exists(commonRules))
        {
            args.Add("--config");
            args.Add(commonRules);
        }

        if (Directory.Exists(javaRules))
        {
            args.Add("--config");
            args.Add(javaRules);
        }

        if (!Directory.Exists(commonRules) && !Directory.Exists(javaRules))
        {
            args.Add("--config");
            args.Add("auto");
        }

        args.Add(context.WorkingFilePath);

        var runResult = await _processRunner.RunAsync(
            new ProcessRunRequest(
                _options.SemgrepCliPath,
                args,
                Path.GetDirectoryName(context.WorkingFilePath),
                Math.Clamp(_options.AnalysisTimeoutSeconds, 5, 120)),
            cancellationToken);

        if (!runResult.Started)
        {
            _logger.LogInformation("Semgrep CLI unavailable ({Error}). Falling back to built-in analyzers.", runResult.ErrorMessage);
            return new AnalyzerExecutionResult(
                ToolName,
                false,
                [],
                $"Semgrep CLI ('{_options.SemgrepCliPath}') is not installed or unavailable on this host; built-in Java static rules were used.");
        }

        if (runResult.TimedOut)
        {
            return new AnalyzerExecutionResult(
                ToolName,
                false,
                [],
                $"Semgrep analysis timed out after {_options.AnalysisTimeoutSeconds}s.");
        }

        // Semgrep exits 0 (no findings or findings) or 1 (findings with --error); parse stdout if JSON is present
        if (string.IsNullOrWhiteSpace(runResult.StandardOutput))
        {
            var warning = string.IsNullOrWhiteSpace(runResult.StandardError)
                ? $"Semgrep exited with code {runResult.ExitCode} and produced no output."
                : $"Semgrep exited with code {runResult.ExitCode}: {runResult.StandardError.Trim()}";
            return new AnalyzerExecutionResult(ToolName, false, [], warning);
        }

        try
        {
            var issues = SemgrepJsonParser.Parse(runResult.StandardOutput, context.SourceCode);
            return new AnalyzerExecutionResult(ToolName, true, issues);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to parse Semgrep JSON output.");
            return new AnalyzerExecutionResult(
                ToolName,
                false,
                [],
                "Semgrep returned output that could not be parsed as JSON.");
        }
    }
}
