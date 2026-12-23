namespace CodeLensAI.Application.Models;

public sealed record LanguageModel(
    string Key,
    string DisplayName,
    string FileExtension,
    bool IsEnabled,
    int Phase,
    string Description,
    string? SampleCode);
