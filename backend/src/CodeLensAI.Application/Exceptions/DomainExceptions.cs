namespace CodeLensAI.Application.Exceptions;

public sealed class RequestValidationException : Exception
{
    public IReadOnlyList<string> Errors { get; }

    public RequestValidationException(string message, IReadOnlyList<string>? errors = null)
        : base(message)
    {
        Errors = errors ?? [message];
    }
}

public sealed class UnsupportedLanguageException : Exception
{
    public UnsupportedLanguageException(string languageKey)
        : base($"Language '{languageKey}' is not currently enabled for analysis in Phase 1.")
    {
    }
}
