using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rafiq.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Infrastructure.Persistence.Configurations
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            // One-to-One: Mother
            builder.HasOne(u => u.MotherProfile)
                   .WithOne(mp => mp.User)
                   .HasForeignKey<MotherProfile>(m => m.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            // One-to-One: Father
            builder.HasOne(u => u.FatherProfile)
                   .WithOne(fp => fp.User)
                   .HasForeignKey<FatherProfile>(f => f.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
