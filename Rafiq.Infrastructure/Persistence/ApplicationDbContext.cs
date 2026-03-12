using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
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
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }


        // Users
        public DbSet<MotherProfile> MotherProfiles { get; set; }
        public DbSet<FatherProfile> FatherProfiles { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }


        // Medical
        public DbSet<Child> Children { get; set; }
        public DbSet<GrowthRecord> GrowthRecords { get; set; }
        public DbSet<Vaccination> Vaccinations { get; set; }
        public DbSet<CryRecording> CryRecordings { get; set; }
        public DbSet<PostpartumSurvey> PostpartumSurveys { get; set; }
        public DbSet<Exercise> Exercises { get; set; }

        // Community
        public DbSet<Post> Posts { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Like> Likes { get; set; }
        public DbSet<CommentLike> CommentLikes { get; set; }
        public DbSet<SavedPost> SavedPosts { get; set; }
        public DbSet<Tag> Tags { get; set; }

        // General
        public DbSet<Article> Articles { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<Memory> Memories { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Food> Foods { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
