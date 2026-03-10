using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rafiq.Domain.Entities.Community;

namespace Rafiq.Infrastructure.Persistence.Configurations
{
    public class SavedPostConfiguration : IEntityTypeConfiguration<SavedPost>
    {
        public void Configure(EntityTypeBuilder<SavedPost> builder)
        {
            // Cascade delete when a Post is deleted
            builder.HasOne(s => s.Post)
                   .WithMany(p => p.SavedByUsers)
                   .HasForeignKey(s => s.PostId)
                   .OnDelete(DeleteBehavior.Cascade);

            // NO ACTION when a MotherProfile is deleted (prevent multiple cascade paths)
            builder.HasOne(s => s.MotherProfile)
                   .WithMany(m => m.SavedPosts)
                   .HasForeignKey(s => s.MotherProfileId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
