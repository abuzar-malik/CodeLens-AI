using CodeLensAI.Domain.Entities;
using CodeLensAI.Domain.Enums;
using CodeLensAI.Infrastructure.Persistence;
using CodeLensAI.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CodeLensAI.IntegrationTests.Persistence;

public class ReviewRepositoryTests
{
    [Fact]
    public async Task Repository_PersistsQueriesAndDeletesReviewWithIssues()
    {
        var options = new DbContextOptionsBuilder<CodeLensDbContext>()
            .UseInMemoryDatabase($"RepoTest_{Guid.NewGuid():N}")
            .Options;

        await using var dbContext = new CodeLensDbContext(options);
        var repository = new ReviewRepository(dbContext);

        var review = new CodeReview
        {
            Id = Guid.NewGuid(),
            LanguageKey = "java",
            FileName = "InvoiceService.java",
            SourceCode = "class InvoiceService {}",
            SourceCodeHash = "abc123",
            Summary = "Clean code",
            OverallScore = 95,
            Status = ReviewStatus.Completed,
            Issues =
            [
                new ReviewIssue
                {
                    Id = Guid.NewGuid(),
                    RuleId = "java-system-out-println",
                    SourceTool = "CodeLens.JavaStatic",
                    Category = IssueCategory.BestPractice,
                    Severity = IssueSeverity.Low,
                    Title = "Console output",
                    Message = "Use logger",
                    Explanation = "Use SLF4J",
                    FixSuggestion = "Replace println",
                    ImprovedCodeExample = "log.info(\"ok\");",
                    LineStart = 1,
                    LineEnd = 1
                }
            ]
        };

        await repository.AddAsync(review);

        var loaded = await repository.GetByIdAsync(review.Id);
        Assert.NotNull(loaded);
        Assert.Single(loaded.Issues);

        var (items, total) = await repository.GetPagedAsync(1, 10, "java", "Invoice");
        Assert.Equal(1, total);
        Assert.Single(items);

        var deleted = await repository.DeleteAsync(review.Id);
        Assert.True(deleted);
        Assert.Null(await repository.GetByIdAsync(review.Id));
    }
}
