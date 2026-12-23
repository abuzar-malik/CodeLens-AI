using CodeLensAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeLensAI.Infrastructure.Persistence.Configurations;

public class ReviewIssueConfiguration : IEntityTypeConfiguration<ReviewIssue>
{
    public void Configure(EntityTypeBuilder<ReviewIssue> builder)
    {
        builder.ToTable("ReviewIssues");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RuleId)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.SourceTool)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Category)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.Severity)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.Message)
            .IsRequired();

        builder.Property(x => x.Explanation)
            .IsRequired();

        builder.Property(x => x.FixSuggestion)
            .IsRequired();

        builder.Property(x => x.ImprovedCodeExample)
            .IsRequired();

        builder.HasIndex(x => x.CodeReviewId);
        builder.HasIndex(x => x.Severity);
    }
}
