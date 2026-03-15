using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rafiq.Domain.Entities.Medical;

namespace Rafiq.Infrastructure.Persistence.Configurations
{
    public class CryRecordingConfiguration : IEntityTypeConfiguration<CryRecording>
    {
        public void Configure(EntityTypeBuilder<CryRecording> builder)
        {
            builder.Property(cr => cr.AudioUrl)
                   .IsRequired(false);

            builder.Property(cr => cr.OriginalFileName)
                   .HasMaxLength(260)
                   .IsRequired();

            builder.Property(cr => cr.ContentType)
                   .HasMaxLength(128);

            builder.HasOne(cr => cr.UploadedBy)
                   .WithMany()
                   .HasForeignKey(cr => cr.UploadedById)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
