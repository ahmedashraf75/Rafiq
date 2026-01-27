using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rafiq.Domain.Entities.Medical;
using Rafiq.Domain.Entities.Medical.Surveys;

namespace Rafiq.Infrastructure.Persistence.Configurations
{
    public class SurveyDefinitionConfiguration : IEntityTypeConfiguration<SurveyDefinition>
    {
        public void Configure(EntityTypeBuilder<SurveyDefinition> builder)
        {
            // Primary key
            builder.HasKey(sd => sd.Id);

            // Required fields
            builder.Property(sd => sd.TitleEn)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(sd => sd.TitleAr)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(sd => sd.Description)
                   .HasMaxLength(1000);

            builder.Property(sd => sd.IsActive)
                   .IsRequired()
                   .HasDefaultValue(true);

            // Unique constraint on English title
            builder.HasIndex(sd => sd.TitleEn)
                   .IsUnique();

            // Relationships
            builder.HasMany(sd => sd.SurveyQuestions)
                   .WithOne(sq => sq.SurveyDefinition)
                   .HasForeignKey(sq => sq.SurveyDefinitionId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(sd => sd.SurveyResponses)
                   .WithOne(sr => sr.SurveyDefinition)
                   .HasForeignKey(sr => sr.SurveyDefinitionId)
                   .OnDelete(DeleteBehavior.NoAction); // Preserve survey definition if responses exist
        }
    }
}
