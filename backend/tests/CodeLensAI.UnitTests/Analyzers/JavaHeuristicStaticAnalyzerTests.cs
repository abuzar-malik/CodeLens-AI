using CodeLensAI.Analyzers.Abstractions;
using CodeLensAI.Analyzers.Java;
using CodeLensAI.Domain.Enums;

namespace CodeLensAI.UnitTests.Analyzers;

public class JavaHeuristicStaticAnalyzerTests
{
    private readonly JavaHeuristicStaticAnalyzer _analyzer = new();

    [Fact]
    public async Task AnalyzeAsync_VulnerableJavaSnippet_DetectsSecurityAndQualityIssues()
    {
        const string source = """
            import java.sql.Connection;
            import java.sql.Statement;

            public class Demo {
                private static final String DB_PASSWORD = "super-secret-password";

                public void check(Connection conn, String username) {
                    try {
                        Statement stmt = conn.createStatement();
                        stmt.executeQuery("SELECT * FROM users WHERE name = '" + username + "'");
                        if (username == "admin") {
                            System.out.println("Hi admin");
                        }
                    } catch (Exception e) {
                    }
                }
            }
            """;

        var context = new AnalyzerContext("java", "Demo.java", source, "Demo.java", ".");
        var result = await _analyzer.AnalyzeAsync(context);

        Assert.True(result.Succeeded);
        Assert.Contains(result.Issues, i => i.RuleId == "java-hardcoded-secret" && i.Severity == IssueSeverity.Critical);
        Assert.Contains(result.Issues, i => i.RuleId == "java-sql-injection-concat" && i.Severity == IssueSeverity.Critical);
        Assert.Contains(result.Issues, i => i.RuleId == "java-string-equality-operator" && i.Severity == IssueSeverity.High);
        Assert.Contains(result.Issues, i => i.RuleId == "java-system-out-println" && i.Severity == IssueSeverity.Low);
        Assert.Contains(result.Issues, i => i.RuleId == "java-empty-catch-block" && i.Severity == IssueSeverity.Medium);
        Assert.Contains(result.Issues, i => i.RuleId == "java-unclosed-resource" && i.Severity == IssueSeverity.High);
    }

    [Fact]
    public async Task AnalyzeAsync_CleanJavaSnippet_ReturnsNoIssues()
    {
        const string source = """
            import java.sql.Connection;
            import java.sql.PreparedStatement;
            import java.sql.ResultSet;
            import java.sql.SQLException;

            public class SafeUserDao {
                public String findEmail(Connection conn, String username) throws SQLException {
                    String sql = "SELECT email FROM users WHERE username = ?";
                    try (PreparedStatement stmt = conn.prepareStatement(sql)) {
                        stmt.setString(1, username);
                        try (ResultSet rs = stmt.executeQuery()) {
                            return rs.next() ? rs.getString("email") : null;
                        }
                    }
                }
            }
            """;

        var context = new AnalyzerContext("java", "SafeUserDao.java", source, "SafeUserDao.java", ".");
        var result = await _analyzer.AnalyzeAsync(context);

        Assert.True(result.Succeeded);
        Assert.Empty(result.Issues);
    }
}
