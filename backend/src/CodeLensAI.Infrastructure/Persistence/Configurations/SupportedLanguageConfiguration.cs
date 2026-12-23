using CodeLensAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeLensAI.Infrastructure.Persistence.Configurations;

public class SupportedLanguageConfiguration : IEntityTypeConfiguration<SupportedLanguage>
{
    public void Configure(EntityTypeBuilder<SupportedLanguage> builder)
    {
        builder.ToTable("SupportedLanguages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Key)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.Key)
            .IsUnique();

        builder.Property(x => x.DisplayName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.FileExtension)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.SampleCode);

        builder.Property(x => x.IsEnabled)
            .HasDefaultValue(false);

        builder.Property(x => x.Phase)
            .HasDefaultValue(2);

        builder.Property(x => x.CreatedAt)
            .IsRequired();
    }
}
