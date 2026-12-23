using CodeLensAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeLensAI.Infrastructure.Persistence.SeedData;

public static class LanguageSeedData
{
    public static IReadOnlyList<SupportedLanguage> GetInitialLanguages() =>
    [
        new SupportedLanguage
        {
            Key = "java",
            DisplayName = "Java",
            FileExtension = ".java",
            IsEnabled = true,
            Phase = 1,
            Description = "Phase 1 active module: non-executing static analysis via Semgrep, PMD/Checkstyle rules, and built-in Java static inspection with AI-enriched explanations.",
            SampleCode = """
                import java.sql.Connection;
                import java.sql.ResultSet;
                import java.sql.Statement;

                public class UserRepository {
                    private static final String DB_PASSWORD = "hardcoded-secret-123";

                    public String findUserEmail(Connection conn, String username) {
                        String email = null;
                        try {
                            Statement stmt = conn.createStatement();
                            String query = "SELECT email FROM users WHERE username = '" + username + "'";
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
                }
                """
        },
        new SupportedLanguage
        {
            Key = "python",
            DisplayName = "Python",
            FileExtension = ".py",
            IsEnabled = false,
            Phase = 2,
            Description = "Planned Phase 2 module: Bandit, Ruff, and Semgrep Python rules."
        },
        new SupportedLanguage
        {
            Key = "javascript",
            DisplayName = "JavaScript",
            FileExtension = ".js",
            IsEnabled = false,
            Phase = 2,
            Description = "Planned Phase 2 module: ESLint and Semgrep JavaScript rules."
        },
        new SupportedLanguage
        {
            Key = "typescript",
            DisplayName = "TypeScript",
            FileExtension = ".ts",
            IsEnabled = false,
            Phase = 2,
            Description = "Planned Phase 2 module: TypeScript ESLint and Semgrep TypeScript rules."
        },
        new SupportedLanguage
        {
            Key = "csharp",
            DisplayName = "C#",
            FileExtension = ".cs",
            IsEnabled = false,
            Phase = 2,
            Description = "Planned Phase 2 module: Roslyn analyzers and Semgrep C# rules."
        },
        new SupportedLanguage
        {
            Key = "go",
            DisplayName = "Go",
            FileExtension = ".go",
            IsEnabled = false,
            Phase = 2,
            Description = "Planned Phase 2 module: gosec, staticcheck, and Semgrep Go rules."
        },
        new SupportedLanguage
        {
            Key = "cpp",
            DisplayName = "C / C++",
            FileExtension = ".cpp",
            IsEnabled = false,
            Phase = 2,
            Description = "Planned Phase 2 module: cppcheck, clang-tidy, and Semgrep C/C++ rules."
        },
        new SupportedLanguage
        {
            Key = "php",
            DisplayName = "PHP",
            FileExtension = ".php",
            IsEnabled = false,
            Phase = 2,
            Description = "Planned Phase 2 module: PHPStan and Semgrep PHP rules."
        },
        new SupportedLanguage
        {
            Key = "ruby",
            DisplayName = "Ruby",
            FileExtension = ".rb",
            IsEnabled = false,
            Phase = 2,
            Description = "Planned Phase 2 module: RuboCop, Brakeman, and Semgrep Ruby rules."
        },
        new SupportedLanguage
        {
            Key = "kotlin",
            DisplayName = "Kotlin",
            FileExtension = ".kt",
            IsEnabled = false,
            Phase = 2,
            Description = "Planned Phase 2 module: detekt and Semgrep Kotlin rules."
        }
    ];

    public static async Task EnsureSeededAsync(CodeLensDbContext dbContext, CancellationToken cancellationToken = default)
    {
        var existingKeys = await dbContext.SupportedLanguages
            .Select(x => x.Key)
            .ToListAsync(cancellationToken);

        var existingSet = new HashSet<string>(existingKeys, StringComparer.OrdinalIgnoreCase);
        var toAdd = GetInitialLanguages()
            .Where(lang => !existingSet.Contains(lang.Key))
            .ToList();

        if (toAdd.Count > 0)
        {
            dbContext.SupportedLanguages.AddRange(toAdd);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
