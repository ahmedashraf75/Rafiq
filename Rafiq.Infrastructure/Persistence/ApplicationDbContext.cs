using Microsoft.EntityFrameworkCore;
using Rafiq.Domain.Entities.Community;
using Rafiq.Domain.Entities.General;
using Rafiq.Domain.Entities.Medical;
using Rafiq.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext,IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        // Users
        public DbSet<User> Users { get; set; }
        public DbSet<MotherProfile> MotherProfiles { get; set; }
        public DbSet<FatherProfile> FatherProfiles { get; set; }


        // Medical
        public DbSet<Child> Children { get; set; }
        public DbSet<GrowthRecord> GrowthRecords { get; set; }
        public DbSet<Vaccination> Vaccinations { get; set; }
        public DbSet<CryRecording> CryRecordings { get; set; }
        public DbSet<PostpartumSurvey> PostpartumSurveys { get; set; }

        // Community
        public DbSet<Post> Posts { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Like> Likes { get; set; }
        public DbSet<Tag> Tags { get; set; }

        // General
        public DbSet<Article> Articles { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
