using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rafiq.Domain.Entities.Medical;
using Rafiq.Domain.Entities.Medical.Surveys;

namespace Rafiq.Infrastructure.Persistence.Configurations
{
    public class SurveyResponseConfiguration : IEntityTypeConfiguration<SurveyResponse>
    {
        public void Configure(EntityTypeBuilder<SurveyResponse> builder)
        {
            // Primary key
            builder.HasKey(sr => sr.Id);

            // Required fields
            builder.Property(sr => sr.TotalScore)
                   .IsRequired();

            builder.Property(sr => sr.RiskLevel)
                   .IsRequired()
                   .HasMaxLength(100)
                   .HasConversion<string>();

            builder.Property(sr => sr.TakenDate)
                   .IsRequired();

            builder.Property(sr => sr.SelectedAnswersJson)
                   .IsRequired()
                   .HasMaxLength(4000);

            builder.Property(sr => sr.HasSuicidalIdeation)
                   .IsRequired()
                   .HasDefaultValue(false);

            // Relationships
            builder.HasOne(sr => sr.SurveyDefinition)
                   .WithMany(sd => sd.SurveyResponses)
                   .HasForeignKey(sr => sr.SurveyDefinitionId)
                   .OnDelete(DeleteBehavior.NoAction); // Preserve survey definition

            builder.HasOne(sr => sr.MotherProfile)
                   .WithMany(mp => mp.PostpartumSurveys)
                   .HasForeignKey(sr => sr.MotherProfileId)
                   .OnDelete(DeleteBehavior.NoAction); // Prevent cascade loop

            // Index for efficient mother profile queries
            builder.HasIndex(sr => sr.MotherProfileId);
            builder.HasIndex(sr => sr.TakenDate);
        }
    }
}
