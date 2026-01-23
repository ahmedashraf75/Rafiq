using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rafiq.Domain.Entities.Medical;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Infrastructure.Persistence.Configurations
{
    public class CryRecordingConfiguration : IEntityTypeConfiguration<CryRecording>
    {
        public void Configure(EntityTypeBuilder<CryRecording> builder)
        {
            builder.HasOne(cr => cr.UploadedBy)
                   .WithMany()
                   .HasForeignKey(cr => cr.UploadedById)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
