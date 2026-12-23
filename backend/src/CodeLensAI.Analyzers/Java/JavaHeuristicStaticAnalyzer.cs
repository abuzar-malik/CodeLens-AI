using System.Text.RegularExpressions;
using CodeLensAI.Analyzers.Abstractions;
using CodeLensAI.Analyzers.Common;
using CodeLensAI.Domain.Enums;

namespace CodeLensAI.Analyzers.Java;

/// <summary>
/// Built-in, non-executing Java static analyzer that performs deterministic pattern and structural checks.
/// Ensures meaningful static findings even when external CLI tools (Semgrep/PMD) are not installed.
/// </summary>
public sealed partial class JavaHeuristicStaticAnalyzer : ICodeAnalyzer
{
    public string LanguageKey => "java";
    public string ToolName => "CodeLens.JavaStatic";

    [GeneratedRegex(@"(?i)\b\w*(password|passwd|pwd|secret|api_?key|token|private_?key)\w*\s*=\s*""[^""]{3,}""", RegexOptions.Compiled)]
    private static partial Regex HardcodedSecretRegex();

    [GeneratedRegex(@"AKIA[0-9A-Z]{16}", RegexOptions.Compiled)]
    private static partial Regex AwsKeyRegex();

    [GeneratedRegex(@"\b(executeQuery|executeUpdate|execute|prepareStatement)\s*\([^;]*\+", RegexOptions.Compiled)]
    private static partial Regex SqlConcatCallRegex();

    [GeneratedRegex(@"\b(String\s+\w+\s*=\s*""[^""]*(SELECT|INSERT|UPDATE|DELETE)\b[^""]*""\s*\+)", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex SqlConcatVarRegex();

    [GeneratedRegex(@"(Runtime\.getRuntime\(\)\.exec\s*\(|new\s+ProcessBuilder\s*\()", RegexOptions.Compiled)]
    private static partial Regex CommandExecutionRegex();

    [GeneratedRegex(@"\b(DocumentBuilderFactory|SAXParserFactory|XMLInputFactory)\.newInstance\s*\(", RegexOptions.Compiled)]
    private static partial Regex XmlFactoryRegex();

    [GeneratedRegex(@"\bnew\s+(java\.util\.)?Random\s*\(", RegexOptions.Compiled)]
    private static partial Regex InsecureRandomRegex();

    [GeneratedRegex(@"(\w+\s*(==|!=)\s*""[^""]*""|""[^""]*""\s*(==|!=)\s*\w+)", RegexOptions.Compiled)]
    private static partial Regex StringEqualityRegex();

    [GeneratedRegex(@"\bSystem\.(out|err)\.(println|print|printf)\s*\(|\.printStackTrace\s*\(\s*\)", RegexOptions.Compiled)]
    private static partial Regex ConsoleOutputRegex();

    [GeneratedRegex(@"\bnew\s+SimpleDateFormat\s*\(", RegexOptions.Compiled)]
    private static partial Regex SimpleDateFormatRegex();

    [GeneratedRegex(@"\b(createStatement|prepareStatement|new\s+FileInputStream|new\s+FileOutputStream|new\s+BufferedReader)\s*\(", RegexOptions.Compiled)]
    private static partial Regex ResourceCreationRegex();

    [GeneratedRegex(@"catch\s*\([^)]+\)\s*\{\s*\}", RegexOptions.Multiline | RegexOptions.Compiled)]
    private static partial Regex EmptyCatchBlockRegex();

    public Task<AnalyzerExecutionResult> AnalyzeAsync(AnalyzerContext context, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var normalized = context.SourceCode.Replace("\r\n", "\n");
        var lines = normalized.Split('\n');
        var issues = new List<RawStaticIssue>();
        var hasXxeProtection = normalized.Contains("disallow-doctype-decl", StringComparison.OrdinalIgnoreCase);

        for (var i = 0; i < lines.Length; i++)
        {
            var lineNumber = i + 1;
            var line = lines[i];
            var trimmed = line.Trim();

            if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("//", StringComparison.Ordinal) || trimmed.StartsWith("*", StringComparison.Ordinal))
            {
                continue;
            }

            if (HardcodedSecretRegex().IsMatch(line) || AwsKeyRegex().IsMatch(line))
            {
                issues.Add(new RawStaticIssue
                {
                    RuleId = "java-hardcoded-secret",
                    SourceTool = ToolName,
                    Category = IssueCategory.Security,
                    Severity = IssueSeverity.Critical,
                    Title = "Hardcoded Secret or Credential",
                    Message = "Potential hardcoded credential or API secret detected in source code.",
                    LineStart = lineNumber,
                    LineEnd = lineNumber,
                    CodeSnippet = trimmed,
                    DefaultExplanation = "Storing passwords, API keys, or tokens directly as string literals exposes credentials to anyone who reads the source code, version history, or compiled bytecode.",
                    DefaultFixSuggestion = "Load sensitive credentials from environment variables, a secrets manager, or externalized configuration injected at runtime.",
                    DefaultImprovedExample = "String dbPassword = System.getenv(\"DB_PASSWORD\");\nif (dbPassword == null || dbPassword.isBlank()) {\n    throw new IllegalStateException(\"Missing DB_PASSWORD environment variable\");\n}"
                });
            }

            if (SqlConcatCallRegex().IsMatch(line) || SqlConcatVarRegex().IsMatch(line))
            {
                issues.Add(new RawStaticIssue
                {
                    RuleId = "java-sql-injection-concat",
                    SourceTool = ToolName,
                    Category = IssueCategory.Security,
                    Severity = IssueSeverity.Critical,
                    Title = "Potential SQL Injection via String Concatenation",
                    Message = "SQL query appears to be built with string concatenation instead of bind parameters.",
                    LineStart = lineNumber,
                    LineEnd = lineNumber,
                    CodeSnippet = trimmed,
                    DefaultExplanation = "Concatenating untrusted input into a SQL string allows attackers to alter the query structure (CWE-89), potentially reading, modifying, or deleting database records.",
                    DefaultFixSuggestion = "Replace Statement string concatenation with a PreparedStatement and '?' parameter placeholders.",
                    DefaultImprovedExample = "String sql = \"SELECT email FROM users WHERE username = ?\";\ntry (PreparedStatement stmt = conn.prepareStatement(sql)) {\n    stmt.setString(1, username);\n    try (ResultSet rs = stmt.executeQuery()) {\n        // read results safely\n    }\n}"
                });
            }

            if (CommandExecutionRegex().IsMatch(line))
            {
                issues.Add(new RawStaticIssue
                {
                    RuleId = "java-command-injection",
                    SourceTool = ToolName,
                    Category = IssueCategory.Security,
                    Severity = IssueSeverity.Critical,
                    Title = "OS Command Execution Risk",
                    Message = "Direct OS process execution detected via Runtime.exec or ProcessBuilder.",
                    LineStart = lineNumber,
                    LineEnd = lineNumber,
                    CodeSnippet = trimmed,
                    DefaultExplanation = "Passing unvalidated or concatenated arguments to OS process APIs can allow command injection (CWE-78) or unintended shell execution.",
                    DefaultFixSuggestion = "Prefer native Java standard library APIs over shell commands. If process execution is mandatory, pass fixed argument lists and validate dynamic values against a strict allowlist.",
                    DefaultImprovedExample = "List<String> command = List.of(\"/usr/bin/env\", \"--\", safeValidatedArg);\nProcessBuilder pb = new ProcessBuilder(command);\npb.redirectErrorStream(true);"
                });
            }

            if (!hasXxeProtection && XmlFactoryRegex().IsMatch(line))
            {
                issues.Add(new RawStaticIssue
                {
                    RuleId = "java-xxe-documentbuilder",
                    SourceTool = ToolName,
                    Category = IssueCategory.Security,
                    Severity = IssueSeverity.High,
                    Title = "XML Parser Missing XXE Protection",
                    Message = "XML parser factory created without disabling external entities or DOCTYPE declarations.",
                    LineStart = lineNumber,
                    LineEnd = lineNumber,
                    CodeSnippet = trimmed,
                    DefaultExplanation = "Default Java XML parser configurations may allow XML External Entity (XXE) processing (CWE-611), enabling local file disclosure or SSRF when parsing untrusted XML.",
                    DefaultFixSuggestion = "Explicitly disable DOCTYPE declarations and external entity resolution on the parser factory before creating a parser.",
                    DefaultImprovedExample = "DocumentBuilderFactory dbf = DocumentBuilderFactory.newInstance();\ndbf.setFeature(\"http://apache.org/xml/features/disallow-doctype-decl\", true);\ndbf.setXIncludeAware(false);\ndbf.setExpandEntityReferences(false);"
                });
            }

            if (InsecureRandomRegex().IsMatch(line))
            {
                issues.Add(new RawStaticIssue
                {
                    RuleId = "java-insecure-random",
                    SourceTool = ToolName,
                    Category = IssueCategory.Security,
                    Severity = IssueSeverity.Medium,
                    Title = "Non-Cryptographic Random Generator",
                    Message = "java.util.Random produces predictable sequences and should not be used for security-sensitive values.",
                    LineStart = lineNumber,
                    LineEnd = lineNumber,
                    CodeSnippet = trimmed,
                    DefaultExplanation = "java.util.Random uses a linear congruential generator whose output can be predicted from observed samples (CWE-338).",
                    DefaultFixSuggestion = "Use java.security.SecureRandom for tokens, session IDs, OTPs, or cryptographic operations.",
                    DefaultImprovedExample = "private static final SecureRandom SECURE_RANDOM = new SecureRandom();\nbyte[] tokenBytes = new byte[32];\nSECURE_RANDOM.nextBytes(tokenBytes);"
                });
            }

            if (StringEqualityRegex().IsMatch(line))
            {
                issues.Add(new RawStaticIssue
                {
                    RuleId = "java-string-equality-operator",
                    SourceTool = ToolName,
                    Category = IssueCategory.Bug,
                    Severity = IssueSeverity.High,
                    Title = "String Reference Comparison with == or !=",
                    Message = "String appears to be compared using reference equality ('==' or '!=') instead of '.equals()'.",
                    LineStart = lineNumber,
                    LineEnd = lineNumber,
                    CodeSnippet = trimmed,
                    DefaultExplanation = "In Java, '==' compares object memory references rather than character contents. Two identical strings constructed at runtime will often evaluate to false with '=='.",
                    DefaultFixSuggestion = "Use Objects.equals(a, b) or place the string literal first (e.g., \"admin\".equals(username)) to avoid NullPointerException.",
                    DefaultImprovedExample = "if (\"admin\".equals(username)) {\n    // safe content comparison\n}"
                });
            }

            if (ConsoleOutputRegex().IsMatch(line))
            {
                issues.Add(new RawStaticIssue
                {
                    RuleId = "java-system-out-println",
                    SourceTool = ToolName,
                    Category = IssueCategory.BestPractice,
                    Severity = IssueSeverity.Low,
                    Title = "Direct Console Output or printStackTrace()",
                    Message = "Avoid System.out/System.err or printStackTrace() in production code; use a structured logger.",
                    LineStart = lineNumber,
                    LineEnd = lineNumber,
                    CodeSnippet = trimmed,
                    DefaultExplanation = "System.out and printStackTrace() bypass log levels, formatting, and centralized log sinks, and can leak sensitive stack trace details.",
                    DefaultFixSuggestion = "Use an SLF4J logger (LoggerFactory.getLogger(...)) with parameterized log messages.",
                    DefaultImprovedExample = "private static final Logger log = LoggerFactory.getLogger(MyClass.class);\nlog.info(\"User check completed for {}\", username);"
                });
            }

            if (SimpleDateFormatRegex().IsMatch(line))
            {
                issues.Add(new RawStaticIssue
                {
                    RuleId = "java-thread-unsafe-dateformat",
                    SourceTool = ToolName,
                    Category = IssueCategory.Bug,
                    Severity = IssueSeverity.Medium,
                    Title = "Thread-Unsafe SimpleDateFormat Usage",
                    Message = "SimpleDateFormat is not thread-safe and can corrupt dates under concurrent access.",
                    LineStart = lineNumber,
                    LineEnd = lineNumber,
                    CodeSnippet = trimmed,
                    DefaultExplanation = "SimpleDateFormat mutates internal calendar state during parse/format calls, causing subtle race conditions if shared across threads.",
                    DefaultFixSuggestion = "Use the immutable, thread-safe java.time.format.DateTimeFormatter from java.time.",
                    DefaultImprovedExample = "private static final DateTimeFormatter DATE_FORMATTER = DateTimeFormatter.ISO_LOCAL_DATE;"
                });
            }

            if (ResourceCreationRegex().IsMatch(line) && !trimmed.StartsWith("try (", StringComparison.Ordinal) && !trimmed.StartsWith("try(", StringComparison.Ordinal))
            {
                issues.Add(new RawStaticIssue
                {
                    RuleId = "java-unclosed-resource",
                    SourceTool = ToolName,
                    Category = IssueCategory.Performance,
                    Severity = IssueSeverity.High,
                    Title = "Resource Opened Without try-with-resources",
                    Message = "JDBC or I/O resource is created outside a try-with-resources block, risking connection or file descriptor leaks.",
                    LineStart = lineNumber,
                    LineEnd = lineNumber,
                    CodeSnippet = trimmed,
                    DefaultExplanation = "If an exception occurs before close() is called, database statements, streams, or readers remain open, leading to resource exhaustion.",
                    DefaultFixSuggestion = "Declare AutoCloseable resources inside a try (...) header so Java closes them automatically on exit.",
                    DefaultImprovedExample = "try (PreparedStatement stmt = conn.prepareStatement(sql);\n     ResultSet rs = stmt.executeQuery()) {\n    // use resources\n}"
                });
            }
        }

        foreach (Match match in EmptyCatchBlockRegex().Matches(normalized))
        {
            var lineStart = normalized[..match.Index].Count(c => c == '\n') + 1;
            var lineEnd = lineStart + match.Value.Count(c => c == '\n');
            issues.Add(new RawStaticIssue
            {
                RuleId = "java-empty-catch-block",
                SourceTool = ToolName,
                Category = IssueCategory.Maintainability,
                Severity = IssueSeverity.Medium,
                Title = "Empty Catch Block Swallows Exceptions",
                Message = "Caught exception is silently ignored inside an empty catch block.",
                LineStart = lineStart,
                LineEnd = lineEnd,
                CodeSnippet = SourceSnippetHelper.ExtractLines(normalized, lineStart, lineEnd),
                DefaultExplanation = "Swallowing exceptions hides root causes during failures, leaves objects in inconsistent states, and makes production debugging much harder.",
                DefaultFixSuggestion = "Log the exception with context, handle the failure explicitly, or rethrow a domain-appropriate exception.",
                DefaultImprovedExample = "catch (SQLException ex) {\n    log.error(\"Database query failed for user {}\", username, ex);\n    throw new IllegalStateException(\"Unable to look up user email\", ex);\n}"
            });
        }

        return Task.FromResult(new AnalyzerExecutionResult(ToolName, true, issues));
    }
}
