namespace CodeLensAI.Application.Models;

public sealed record SubmitReviewCommand(
    string LanguageKey,
    string SourceCode,
    string? FileName);
