# CodeLens-AI Architecture

## Overview

CodeLens-AI is a modular, non-executing static code analysis and AI-assisted code review platform.
**Phase 1** delivers full end-to-end support for **Java** while establishing clean abstractions so additional languages (Python, JavaScript, TypeScript, C#, Go, C/C++, PHP, Ruby, Kotlin) can be plugged in incrementally.

## Security Boundaries

1. **Zero Code Execution**: Submitted snippets are written only as passive text files into isolated temporary directories (`analyzers/tmp/<guid>/`), scanned by static analyzers, and immediately deleted in a `finally` block. User code is never compiled into runnable binaries or executed.
2. **Safe Process Execution**: `CliProcessRunner` invokes external analyzers (`semgrep`, `pmd`) with `UseShellExecute = false`, explicit `ArgumentList`, and strict `ANALYSIS_TIMEOUT_SECONDS` limits.
3. **Resilient Fallbacks**:
   - If `semgrep` or `pmd` is not installed on the host, `JavaHeuristicStaticAnalyzer` still performs deterministic Java static checks and surfaces an informational warning in the report.
   - If `OPENAI_API_KEY` is omitted or unreachable, `OpenAiResponsesClient` falls back to rule-based explanations and fix examples with a warning.

## Layer Responsibilities

- `CodeLensAI.Domain`: Core entities (`CodeReview`, `ReviewIssue`, `SupportedLanguage`) and enums (`IssueSeverity`, `IssueCategory`, `ReviewStatus`).
- `CodeLensAI.Application`: Orchestration (`CodeReviewService`, `LanguageService`, `InputValidationService`) and clean interfaces (`IStaticAnalysisOrchestrator`, `IAiReviewClient`, `IReviewRepository`, `ILanguageRepository`, `IProcessRunner`).
- `CodeLensAI.Analyzers`: Modular analyzer abstraction (`ICodeAnalyzer`, `ILanguageAnalyzerModule`, `IAnalyzerRegistry`), shared parsers (`SemgrepJsonParser`, `SarifParser`), and the Phase 1 Java module (`JavaHeuristicStaticAnalyzer`, `JavaSemgrepAnalyzer`, `JavaPmdAnalyzer`).
- `CodeLensAI.Infrastructure`: EF Core MSSQL persistence (`CodeLensDbContext`, configurations, repositories, seed data), OpenAI Responses API client with Structured Outputs (`OpenAiResponsesClient`, `OpenAiReviewJsonSchema`), and `CliProcessRunner`.
- `CodeLensAI.Api`: ASP.NET Core Web API controllers, DTOs, Swagger/OpenAPI, CORS, and RFC 7807 `ExceptionHandlingMiddleware`.
- `frontend/`: React + TypeScript + Tailwind CSS UI for submitting code, inspecting reports, and managing review history.
