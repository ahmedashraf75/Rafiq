using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rafiq.Domain.Entities.Community;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Infrastructure.Persistence.Configurations
{
    public class PostConfiguration:IEntityTypeConfiguration<Post>
    {
        public void Configure(EntityTypeBuilder<Post> builder)
        {
            builder.HasOne(p => p.MotherProfile)
                .WithMany(mp => mp.Posts)
                .HasForeignKey(p => p.MotherProfileId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
