using CodeLensAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeLensAI.Infrastructure.Persistence;

public class CodeLensDbContext : DbContext
{
    public CodeLensDbContext(DbContextOptions<CodeLensDbContext> options) : base(options)
    {
    }

    public DbSet<SupportedLanguage> SupportedLanguages => Set<SupportedLanguage>();
    public DbSet<CodeReview> CodeReviews => Set<CodeReview>();
    public DbSet<ReviewIssue> ReviewIssues => Set<ReviewIssue>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CodeLensDbContext).Assembly);
    }
}
