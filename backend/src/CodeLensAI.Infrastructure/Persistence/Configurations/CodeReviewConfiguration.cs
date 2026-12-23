using CodeLensAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeLensAI.Infrastructure.Persistence.Configurations;

public class CodeReviewConfiguration : IEntityTypeConfiguration<CodeReview>
{
    public void Configure(EntityTypeBuilder<CodeReview> builder)
    {
        builder.ToTable("CodeReviews");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.LanguageKey)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.SourceCode)
            .IsRequired();

        builder.Property(x => x.SourceCodeHash)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(x => x.Summary)
            .IsRequired();

        builder.Property(x => x.OverallScore)
            .HasDefaultValue(100);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.WarningsJson)
            .IsRequired()
            .HasDefaultValue("[]");

        builder.Property(x => x.AiModelUsed)
            .HasMaxLength(100);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired();

        builder.HasIndex(x => x.CreatedAt);
        builder.HasIndex(x => x.LanguageKey);

        builder.HasMany(x => x.Issues)
            .WithOne(x => x.CodeReview)
            .HasForeignKey(x => x.CodeReviewId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
