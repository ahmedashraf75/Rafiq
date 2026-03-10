using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Rafiq.Domain.Entities.Community;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Infrastructure.Persistence.Configurations
{
    public class CommentConfiguration : IEntityTypeConfiguration<Comment>
    {
        public void Configure(EntityTypeBuilder<Comment> builder)
        {
            // Relationship with Post (Cascade is fine here)
            builder.HasOne(c => c.Post)
                   .WithMany(p => p.Comments)
                   .HasForeignKey(c => c.PostId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relationship with Mother (STOP Cascade to prevent loops)
            builder.HasOne(c => c.MotherProfile) 
                   .WithMany(mp => mp.Comments)
                   .HasForeignKey(c => c.MotherProfileId)
                   .OnDelete(DeleteBehavior.NoAction);

            // Self-referencing Relationship for Nested Replies (STOP Cascade to prevent loops)
            builder.HasOne(c => c.ParentComment)
                   .WithMany(p => p.Replies)
                   .HasForeignKey(c => c.ParentCommentId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
