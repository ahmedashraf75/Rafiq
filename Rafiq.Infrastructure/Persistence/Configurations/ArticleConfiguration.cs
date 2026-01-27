using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rafiq.Domain.Entities.General;

namespace Rafiq.Infrastructure.Persistence.Configurations
{
    public class ArticleConfiguration : IEntityTypeConfiguration<Article>
    {
        public void Configure(EntityTypeBuilder<Article> builder)
        {
            // Primary key
            builder.HasKey(a => a.Id);

            // Required fields
            builder.Property(a => a.TitleEn)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(a => a.TitleAr)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(a => a.ContentEn)
                   .IsRequired();

            builder.Property(a => a.ContentAr)
                   .IsRequired();

            builder.Property(a => a.SummaryEn)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(a => a.SummaryAr)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(a => a.ImageUrl)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(a => a.Category)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(a => a.ReadTimeMinutes)
                   .IsRequired();

            builder.Property(a => a.IsGeneral)
                   .IsRequired()
                   .HasDefaultValue(true);

            // Enum conversion for TargetRiskLevel (nullable)
            builder.Property(a => a.TargetRiskLevel)
                   .HasConversion<string>();

            builder.Property(a => a.IsActive)
                   .IsRequired()
                   .HasDefaultValue(true);

            // Indexes
            builder.HasIndex(a => a.Category);
            builder.HasIndex(a => a.IsActive);
            builder.HasIndex(a => a.TargetRiskLevel);
        }
    }
}
