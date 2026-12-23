using CodeLensAI.Analyzers.Abstractions;
using CodeLensAI.Analyzers.Common;
using CodeLensAI.Analyzers.Java;
using CodeLensAI.Domain.Enums;
using Microsoft.Extensions.Logging.Abstractions;

namespace CodeLensAI.UnitTests.Analyzers;

public class ParserAndRegistryTests
{
    [Fact]
    public void SemgrepJsonParser_ValidOutput_ParsesIssuesCorrectly()
    {
        const string semgrepJson = """
            {
              "results": [
                {
                  "check_id": "analyzers.semgrep.java.java-sql-injection-concat",
                  "path": "Demo.java",
                  "start": { "line": 4, "col": 9 },
                  "end": { "line": 4, "col": 52 },
                  "extra": {
                    "message": "Potential SQL injection via string concatenation.",
                    "severity": "ERROR",
                    "lines": "stmt.executeQuery(\"SELECT * FROM users WHERE id=\" + id);",
                    "metadata": { "category": "security" }
                  }
                }
              ]
            }
            """;

        var issues = SemgrepJsonParser.Parse(semgrepJson, "line1\nline2\nline3\nstmt.executeQuery(...);");

        var issue = Assert.Single(issues);
        Assert.Equal("Semgrep", issue.SourceTool);
        Assert.Equal(IssueSeverity.High, issue.Severity);
        Assert.Equal(IssueCategory.Security, issue.Category);
        Assert.Equal(4, issue.LineStart);
        Assert.Equal(9, issue.ColumnStart);
    }

    [Fact]
    public void SarifParser_ValidSarifV210_ParsesFindings()
    {
        const string sarif = """
            {
              "version": "2.1.0",
              "runs": [
                {
                  "tool": { "driver": { "name": "PMD" } },
                  "results": [
                    {
                      "ruleId": "EmptyCatchBlock",
                      "level": "warning",
                      "message": { "text": "Avoid empty catch blocks" },
                      "locations": [
                        {
                          "physicalLocation": {
                            "region": { "startLine": 12, "endLine": 14, "startColumn": 5 }
                          }
                        }
                      ]
                    }
                  ]
                }
              ]
            }
            """;

        var issues = SarifParser.Parse(sarif, string.Join('\n', Enumerable.Repeat("code();", 15)));

        var issue = Assert.Single(issues);
        Assert.Equal("PMD", issue.SourceTool);
        Assert.Equal("EmptyCatchBlock", issue.RuleId);
        Assert.Equal(IssueSeverity.Medium, issue.Severity);
        Assert.Equal(12, issue.LineStart);
        Assert.Equal(14, issue.LineEnd);
    }

    [Fact]
    public void AnalyzerRegistry_RegistersJavaModuleCaseInsensitively()
    {
        var runner = new FakeProcessRunner();
        var options = new AnalyzerOptions();
        var module = new JavaLanguageModule(
            new JavaHeuristicStaticAnalyzer(),
            new JavaSemgrepAnalyzer(runner, options, NullLogger<JavaSemgrepAnalyzer>.Instance),
            new JavaPmdAnalyzer(runner, options, NullLogger<JavaPmdAnalyzer>.Instance));

        var registry = new AnalyzerRegistry([module]);

        Assert.True(registry.IsLanguageSupported("JAVA"));
        Assert.False(registry.IsLanguageSupported("python"));
        Assert.Equal(3, registry.GetAnalyzers("java").Count);
    }

    private sealed class FakeProcessRunner : CodeLensAI.Application.Interfaces.IProcessRunner
    {
        public Task<CodeLensAI.Application.Models.ProcessRunResult> RunAsync(
            CodeLensAI.Application.Models.ProcessRunRequest request,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new CodeLensAI.Application.Models.ProcessRunResult(
                false, false, -1, string.Empty, string.Empty, "Not installed"));
        }
    }
}
