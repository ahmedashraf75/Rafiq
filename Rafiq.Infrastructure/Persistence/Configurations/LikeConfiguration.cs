using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rafiq.Domain.Entities.Community;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Infrastructure.Persistence.Configurations
{
    public class LikeConfiguration : IEntityTypeConfiguration<Like>
    {
        public void Configure(EntityTypeBuilder<Like> builder)
        {
            // 1. The Composite Key (The "Double Lock")
            // This says: "A Mother cannot like the SAME post twice."
            builder.HasKey(l => new { l.MotherProfileId, l.PostId });


            // 3. Relationship: Mother -> Like
            // If the Mother is deleted, we use NoAction to avoid the "Cycle" error.
            // (Because the Post will delete the Like anyway).
            builder.HasOne(l => l.MotherProfile)
                   .WithMany() 
                   .HasForeignKey(l => l.MotherProfileId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
