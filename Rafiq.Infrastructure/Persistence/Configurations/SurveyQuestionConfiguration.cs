using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rafiq.Domain.Entities.Medical;
using Rafiq.Domain.Entities.Medical.Surveys;

namespace Rafiq.Infrastructure.Persistence.Configurations
{
    public class SurveyQuestionConfiguration : IEntityTypeConfiguration<SurveyQuestion>
    {
        public void Configure(EntityTypeBuilder<SurveyQuestion> builder)
        {
            // Primary key
            builder.HasKey(sq => sq.Id);

            // Required fields
            builder.Property(sq => sq.QuestionTextEn)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(sq => sq.QuestionTextAr)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(sq => sq.OptionsEnJson)
                   .IsRequired()
                   .HasMaxLength(1500);

            builder.Property(sq => sq.OptionsArJson)
                   .IsRequired()
                   .HasMaxLength(1500);

            builder.Property(sq => sq.QuestionOrder)
                   .IsRequired();

            builder.Property(sq => sq.IsCritical)
                   .IsRequired()
                   .HasDefaultValue(false);

            // Index for efficient querying by survey and order
            builder.HasIndex(sq => new { sq.SurveyDefinitionId, sq.QuestionOrder })
                   .IsUnique();

            // Relationship
            builder.HasOne(sq => sq.SurveyDefinition)
                   .WithMany(sd => sd.SurveyQuestions)
                   .HasForeignKey(sq => sq.SurveyDefinitionId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
