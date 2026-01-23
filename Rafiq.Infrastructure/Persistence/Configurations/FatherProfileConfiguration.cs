using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rafiq.Domain.Entities.Community;
using Rafiq.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Infrastructure.Persistence.Configurations
{
    public class FatherProfileConfiguration : IEntityTypeConfiguration<FatherProfile>
    {
        public void Configure(EntityTypeBuilder<FatherProfile> builder)
        {
            //The nave called user is the one and what is inside her is the second part of the one to one relationship
            //and the foreign connect both inside the father profile is the foreign key
            builder.HasOne(f => f.User)
                   .WithOne(u => u.FatherProfile)
                   .HasForeignKey<FatherProfile>(f => f.UserId)
                   .OnDelete(DeleteBehavior.NoAction);

            
            builder.HasOne(f => f.LinkedMotherProfile)
                   .WithMany() 
                   .HasForeignKey(f => f.LinkedMotherProfileId)
                   .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
