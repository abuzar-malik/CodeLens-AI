using CodeLensAI.Application.Exceptions;
using CodeLensAI.Application.Interfaces;
using CodeLensAI.Application.Models;
using CodeLensAI.Application.Services;
using CodeLensAI.Domain.Entities;
using CodeLensAI.Domain.Enums;
using Microsoft.Extensions.Logging.Abstractions;

namespace CodeLensAI.UnitTests.Services;

public class CodeReviewServiceTests
{
    [Fact]
    public void InputValidationService_DetectsEmptyCodeAndSecretPatterns()
    {
        var validator = new InputValidationService();

        var emptyResult = validator.ValidateSubmission("java", "   ", "Test.java", ".java");
        Assert.False(emptyResult.IsValid);

        var secretResult = validator.ValidateSubmission(
            "java",
            "String key = \"AKIAIOSFODNN7EXAMPLE\";",
            "../unsafe/MyFile",
            ".java");

        Assert.True(secretResult.IsValid);
        Assert.Equal("MyFile.java", secretResult.SanitizedFileName);
        Assert.Single(secretResult.SecurityWarnings);
    }

    [Fact]
    public async Task SubmitReviewAsync_UnsupportedLanguage_ThrowsUnsupportedLanguageException()
    {
        var service = BuildService();

        await Assert.ThrowsAsync<UnsupportedLanguageException>(() =>
            service.SubmitReviewAsync(new SubmitReviewCommand("python", "print('hello')", "app.py")));
    }

    [Fact]
    public async Task SubmitReviewAsync_ValidJavaCode_SavesAndReturnsReport()
    {
        var repo = new InMemoryReviewRepo();
        var service = BuildService(repo);

        var report = await service.SubmitReviewAsync(
            new SubmitReviewCommand("java", "public class App { void run() { System.out.println(\"hi\"); } }", "App.java"));

        Assert.Equal("java", report.LanguageKey);
        Assert.Equal("App.java", report.FileName);
        Assert.Single(report.Issues);
        Assert.Equal(ReviewStatus.CompletedWithWarnings, report.Status);
        Assert.NotNull(await repo.GetByIdAsync(report.Id));
    }

    private static CodeReviewService BuildService(InMemoryReviewRepo? reviewRepo = null)
    {
        return new CodeReviewService(
            new FakeLanguageRepo(),
            reviewRepo ?? new InMemoryReviewRepo(),
            new FakeStaticOrchestrator(),
            new FakeAiClient(),
            new InputValidationService(),
            NullLogger<CodeReviewService>.Instance);
    }

    private sealed class FakeLanguageRepo : ILanguageRepository
    {
        private static readonly List<SupportedLanguage> Languages =
        [
            new() { Id = 1, Key = "java", DisplayName = "Java", FileExtension = ".java", IsEnabled = true, Phase = 1 },
            new() { Id = 2, Key = "python", DisplayName = "Python", FileExtension = ".py", IsEnabled = false, Phase = 2 }
        ];

        public Task<IReadOnlyList<SupportedLanguage>> GetAllAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<SupportedLanguage>>(Languages);

        public Task<SupportedLanguage?> GetByKeyAsync(string key, CancellationToken cancellationToken = default) =>
            Task.FromResult(Languages.FirstOrDefault(l => l.Key.Equals(key, StringComparison.OrdinalIgnoreCase)));
    }

    private sealed class InMemoryReviewRepo : IReviewRepository
    {
        private readonly List<CodeReview> _store = [];

        public Task<CodeReview> AddAsync(CodeReview review, CancellationToken cancellationToken = default)
        {
            _store.Add(review);
            return Task.FromResult(review);
        }

        public Task<CodeReview?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_store.FirstOrDefault(x => x.Id == id));

        public Task<(IReadOnlyList<CodeReview> Items, int TotalCount)> GetPagedAsync(
            int page, int pageSize, string? languageKey = null, string? search = null, CancellationToken cancellationToken = default) =>
            Task.FromResult<(IReadOnlyList<CodeReview>, int)>((_store, _store.Count));

        public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_store.RemoveAll(x => x.Id == id) > 0);
    }

    private sealed class FakeStaticOrchestrator : IStaticAnalysisOrchestrator
    {
        public bool IsLanguageSupported(string languageKey) => languageKey.Equals("java", StringComparison.OrdinalIgnoreCase);

        public Task<StaticAnalysisOutput> AnalyzeAsync(
            string languageKey, string fileName, string sourceCode, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new StaticAnalysisOutput(
                true,
                [
                    new UnifiedIssueModel
                    {
                        RuleId = "java-system-out-println",
                        SourceTool = "CodeLens.JavaStatic",
                        Category = IssueCategory.BestPractice,
                        Severity = IssueSeverity.Low,
                        Title = "Console Output",
                        Message = "Use logger",
                        LineStart = 1,
                        LineEnd = 1
                    }
                ],
                ["Semgrep not installed"]));
        }
    }

    private sealed class FakeAiClient : IAiReviewClient
    {
        public Task<AiReviewEnrichmentResult> EnrichReviewAsync(
            string languageKey, string fileName, string sourceCode, IReadOnlyList<UnifiedIssueModel> staticIssues, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new AiReviewEnrichmentResult
            {
                Summary = "1 minor issue found.",
                OverallScore = 97,
                ModelUsed = "test-model",
                Enrichments =
                [
                    new AiIssueEnrichment
                    {
                        IssueKey = "java-system-out-println:1:0",
                        Title = "Replace System.out with SLF4J",
                        Explanation = "Direct stdout bypasses structured logging.",
                        FixSuggestion = "Use LoggerFactory.",
                        ImprovedCodeExample = "log.info(\"hi\");"
                    }
                ]
            });
        }
    }
}
