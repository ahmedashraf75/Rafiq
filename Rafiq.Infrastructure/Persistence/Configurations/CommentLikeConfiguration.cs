using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rafiq.Domain.Entities.Community;

namespace Rafiq.Infrastructure.Persistence.Configurations
{
    public class CommentLikeConfiguration : IEntityTypeConfiguration<CommentLike>
    {
        public void Configure(EntityTypeBuilder<CommentLike> builder)
        {
            // Cascade delete when a Comment is deleted
            builder.HasOne(cl => cl.Comment)
                   .WithMany(c => c.Likes)
                   .HasForeignKey(cl => cl.CommentId)
                   .OnDelete(DeleteBehavior.Cascade);

            // NO ACTION when a MotherProfile is deleted (prevent multiple cascade paths)
            builder.HasOne(cl => cl.MotherProfile)
                   .WithMany(m => m.CommentLikes)
                   .HasForeignKey(cl => cl.MotherProfileId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
