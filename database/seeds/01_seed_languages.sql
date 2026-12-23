-- CodeLens-AI Initial Seed Data
-- Phase 1 enables Java analysis first; additional languages are pre-registered as upcoming (Phase 2).
USE [CodeLensAiDb];
GO

MERGE dbo.SupportedLanguages AS target
USING (VALUES
    (N'java', N'Java', N'.java', CAST(1 AS BIT), 1,
     N'Phase 1 active module: non-executing static analysis via Semgrep, PMD/Checkstyle rules, and built-in Java AST/pattern inspection with AI-enriched explanations.',
     N'import java.sql.Connection;
import java.sql.ResultSet;
import java.sql.Statement;

public class UserRepository {
    private static final String DB_PASSWORD = "hardcoded-secret-123";

    public String findUserEmail(Connection conn, String username) {
        String email = null;
        try {
            Statement stmt = conn.createStatement();
            String query = "SELECT email FROM users WHERE username = ''" + username + "''";
            ResultSet rs = stmt.executeQuery(query);
            if (rs.next()) {
                email = rs.getString("email");
            }
            if (username == "admin") {
                System.out.println("Admin login checked");
            }
        } catch (Exception e) {
        }
        return email;
    }
}'),
    (N'python', N'Python', N'.py', CAST(0 AS BIT), 2,
     N'Planned Phase 2 module: Bandit, Ruff, and Semgrep Python rules.', NULL),
    (N'javascript', N'JavaScript', N'.js', CAST(0 AS BIT), 2,
     N'Planned Phase 2 module: ESLint and Semgrep JavaScript rules.', NULL),
    (N'typescript', N'TypeScript', N'.ts', CAST(0 AS BIT), 2,
     N'Planned Phase 2 module: TypeScript ESLint and Semgrep TypeScript rules.', NULL),
    (N'csharp', N'C#', N'.cs', CAST(0 AS BIT), 2,
     N'Planned Phase 2 module: Roslyn analyzers and Semgrep C# rules.', NULL),
    (N'go', N'Go', N'.go', CAST(0 AS BIT), 2,
     N'Planned Phase 2 module: gosec, staticcheck, and Semgrep Go rules.', NULL),
    (N'cpp', N'C / C++', N'.cpp', CAST(0 AS BIT), 2,
     N'Planned Phase 2 module: cppcheck, clang-tidy, and Semgrep C/C++ rules.', NULL),
    (N'php', N'PHP', N'.php', CAST(0 AS BIT), 2,
     N'Planned Phase 2 module: PHPStan and Semgrep PHP rules.', NULL),
    (N'ruby', N'Ruby', N'.rb', CAST(0 AS BIT), 2,
     N'Planned Phase 2 module: RuboCop, Brakeman, and Semgrep Ruby rules.', NULL),
    (N'kotlin', N'Kotlin', N'.kt', CAST(0 AS BIT), 2,
     N'Planned Phase 2 module: detekt and Semgrep Kotlin rules.', NULL)
) AS source ([Key], DisplayName, FileExtension, IsEnabled, Phase, Description, SampleCode)
ON target.[Key] = source.[Key]
WHEN MATCHED THEN
    UPDATE SET
        DisplayName = source.DisplayName,
        FileExtension = source.FileExtension,
        IsEnabled = source.IsEnabled,
        Phase = source.Phase,
        Description = source.Description,
        SampleCode = source.SampleCode
WHEN NOT MATCHED THEN
    INSERT ([Key], DisplayName, FileExtension, IsEnabled, Phase, Description, SampleCode)
    VALUES (source.[Key], source.DisplayName, source.FileExtension, source.IsEnabled, source.Phase, source.Description, source.SampleCode);
GO
