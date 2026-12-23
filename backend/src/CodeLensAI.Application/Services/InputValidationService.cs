using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace CodeLensAI.Application.Services;

public sealed partial class InputValidationService
{
    public const int MaxSourceCodeBytes = 100 * 1024; // 100 KB

    [GeneratedRegex(@"(?i)(AKIA[0-9A-Z]{16}|-----BEGIN (RSA |EC |DSA |OPENSSH )?PRIVATE KEY-----|sk-[a-zA-Z0-9]{20,})", RegexOptions.Compiled)]
    private static partial Regex SensitiveSecretPatternRegex();

    public ValidationResult ValidateSubmission(string languageKey, string sourceCode, string? fileName, string defaultExtension)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(languageKey))
        {
            errors.Add("Language key is required.");
        }

        if (string.IsNullOrWhiteSpace(sourceCode))
        {
            errors.Add("Source code cannot be empty.");
        }
        else if (Encoding.UTF8.GetByteCount(sourceCode) > MaxSourceCodeBytes)
        {
            errors.Add($"Source code exceeds the maximum allowed size of {MaxSourceCodeBytes / 1024} KB.");
        }

        var sanitizedFileName = SanitizeFileName(fileName, defaultExtension);
        var warnings = new List<string>();

        if (!string.IsNullOrEmpty(sourceCode) && SensitiveSecretPatternRegex().IsMatch(sourceCode))
        {
            warnings.Add("Potential secret/key material detected in submitted snippet. Remember never to paste real passwords, API keys, or proprietary code.");
        }

        return new ValidationResult(errors.Count == 0, errors, warnings, sanitizedFileName);
    }

    public static string SanitizeFileName(string? fileName, string defaultExtension)
    {
        var fallback = $"Snippet{defaultExtension}";
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return fallback;
        }

        var baseName = Path.GetFileName(fileName.Trim());
        var cleaned = new string(baseName
            .Where(ch => char.IsLetterOrDigit(ch) || ch is '.' or '_' or '-')
            .ToArray());

        if (string.IsNullOrWhiteSpace(cleaned) || cleaned.StartsWith('.'))
        {
            return fallback;
        }

        if (!cleaned.EndsWith(defaultExtension, StringComparison.OrdinalIgnoreCase))
        {
            cleaned = Path.GetFileNameWithoutExtension(cleaned) + defaultExtension;
        }

        return cleaned.Length > 120 ? cleaned[..120] : cleaned;
    }

    public static string ComputeSha256(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexStringLower(bytes);
    }

    public sealed record ValidationResult(
        bool IsValid,
        IReadOnlyList<string> Errors,
        IReadOnlyList<string> SecurityWarnings,
        string SanitizedFileName);
}
