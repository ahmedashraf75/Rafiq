using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rafiq.Domain.Entities.General;
using Rafiq.Domain.Entities.Medical;
using Rafiq.Domain.Entities.Users;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Rafiq.Infrastructure.Persistence
{
    public static class ApplicationDbSeeder
    {
        public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default)
        {
            using var scope = services.CreateScope();
            var scopedServices = scope.ServiceProvider;
            var context = scopedServices.GetRequiredService<ApplicationDbContext>();

            if (context.Database.IsRelational())
            {
                await context.Database.MigrateAsync(cancellationToken);
            }

            await SeedAsync(scopedServices, cancellationToken);
        }

        private static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken)
        {
            var context = services.GetRequiredService<ApplicationDbContext>();

            // Keep this idempotent: if seeded already, do nothing.
            var hasSeedData = await context.MotherProfiles.AnyAsync(cancellationToken)
                || await context.FatherProfiles.AnyAsync(cancellationToken)
                || await context.Children.AnyAsync(cancellationToken)
                || await context.Exercises.AnyAsync(cancellationToken)
                || await context.Articles.AnyAsync(cancellationToken)
                || await context.Foods.AnyAsync(cancellationToken)
                || await context.Vaccinations.AnyAsync(cancellationToken);

            if (hasSeedData)
            {
                return;
            }

            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

            await EnsureRoleAsync(roleManager, "Mother Profile");
            await EnsureRoleAsync(roleManager, "Father Profile");

            var mothers = new List<(ApplicationUser User, MotherProfile Profile)>();
            var fathers = new List<(ApplicationUser User, FatherProfile Profile)>();
            var children = new List<Child>();

            var motherNames = new[]
            {
                ("Nora", "Hassan"),
                ("Salma", "Adel"),
                ("Mariam", "Kareem")
            };

            var fatherNames = new[]
            {
                ("Omar", "Hassan"),
                ("Youssef", "Adel"),
                ("Karim", "Kareem")
            };

            for (var i = 0; i < 3; i++)
            {
                var motherEmail = $"seed.mother{i + 1}@rafiq.local";
                var motherUser = await CreateUserAsync(
                    userManager,
                    motherEmail,
                    motherNames[i].Item1,
                    motherNames[i].Item2,
                    cancellationToken);

                if (!await userManager.IsInRoleAsync(motherUser, "Mother Profile"))
                {
                    await userManager.AddToRoleAsync(motherUser, "Mother Profile");
                }

                var motherProfile = new MotherProfile
                {
                    UserId = motherUser.Id,
                    IsPregnant = i != 2,
                    PregnancyDueDate = i != 2 ? DateTime.UtcNow.Date.AddDays(60 + (i * 20)) : null,
                    Bio = $"Seed mother profile {i + 1}"
                };

                context.MotherProfiles.Add(motherProfile);
                mothers.Add((motherUser, motherProfile));
            }

            await context.SaveChangesAsync(cancellationToken);

            for (var i = 0; i < 3; i++)
            {
                var fatherEmail = $"seed.father{i + 1}@rafiq.local";
                var fatherUser = await CreateUserAsync(
                    userManager,
                    fatherEmail,
                    fatherNames[i].Item1,
                    fatherNames[i].Item2,
                    cancellationToken);

                if (!await userManager.IsInRoleAsync(fatherUser, "Father Profile"))
                {
                    await userManager.AddToRoleAsync(fatherUser, "Father Profile");
                }

                var fatherProfile = new FatherProfile
                {
                    UserId = fatherUser.Id,
                    PartnerEmail = mothers[i].User.Email ?? string.Empty,
                    IsConnectionApproved = true,
                    LinkedMotherProfileId = mothers[i].Profile.Id
                };

                context.FatherProfiles.Add(fatherProfile);
                fathers.Add((fatherUser, fatherProfile));
            }

            var childData = new[]
            {
                ("Lina", "Hassan", ChildGender.girl, DateTime.UtcNow.Date.AddMonths(-4)),
                ("Adam", "Adel", ChildGender.boy, DateTime.UtcNow.Date.AddMonths(-6)),
                ("Mila", "Kareem", ChildGender.girl, DateTime.UtcNow.Date.AddMonths(-2))
            };

            for (var i = 0; i < 3; i++)
            {
                var child = new Child
                {
                    FirstName = childData[i].Item1,
                    LastName = childData[i].Item2,
                    Gender = childData[i].Item3,
                    DateOfBirth = childData[i].Item4,
                    MotherProfileId = mothers[i].Profile.Id,
                    Height = 58 + (i * 2),
                    Weight = 5 + i,
                    BloodType = i switch
                    {
                        0 => "A+",
                        1 => "O+",
                        _ => "B+"
                    }
                };

                context.Children.Add(child);
                children.Add(child);
            }

            context.Exercises.AddRange(BuildExercises());
            context.Articles.AddRange(BuildArticles());
            context.Foods.AddRange(BuildFoods());

            await context.SaveChangesAsync(cancellationToken);

            context.Vaccinations.AddRange(BuildVaccinations(children));
            await context.SaveChangesAsync(cancellationToken);
        }

        private static async Task EnsureRoleAsync(RoleManager<IdentityRole<Guid>> roleManager, string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
            }
        }

        private static async Task<ApplicationUser> CreateUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string firstName,
            string lastName,
            CancellationToken cancellationToken)
        {
            var existing = await userManager.FindByEmailAsync(email);
            if (existing != null)
            {
                return existing;
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                DateOfBirth = new DateTime(1993, 1, 1),
                IsActive = true,
                IsEmailVerified = true,
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString()
            };

            var createResult = await userManager.CreateAsync(user, "P@ssw0rd123!");
            if (!createResult.Succeeded)
            {
                var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to create seed user '{email}': {errors}");
            }

            cancellationToken.ThrowIfCancellationRequested();
            return user;
        }

        private static List<Exercise> BuildExercises()
        {
            var exercises = new List<Exercise>();
            for (var i = 1; i <= 30; i++)
            {
                exercises.Add(new Exercise
                {
                    Title = $"Pregnancy Exercise {i}",
                    ShortSummary = $"Short guidance for exercise {i}.",
                    FullDescription = $"Exercise {i} helps maintain mobility, breathing rhythm, and comfort during pregnancy. Practice with gentle pace and proper hydration.",
                    ImageUrl = $"https://example.com/exercises/exercise-{i}.jpg",
                    TargetTrimester = (Trimester)(((i - 1) % 3) + 1)
                });
            }

            return exercises;
        }

        private static List<Article> BuildArticles()
        {
            var topics = new[]
            {
                "Pregnancy health",
                "Childbirth preparation",
                "Newborn care"
            };

            var categories = new[]
            {
                "Pregnancy",
                "Childbirth",
                "BabyCare"
            };

            var articles = new List<Article>();
            for (var i = 1; i <= 30; i++)
            {
                var topicIndex = (i - 1) % topics.Length;
                var topic = topics[topicIndex];
                var category = categories[topicIndex];

                articles.Add(new Article
                {
                    TitleEn = $"{topic} article {i}",
                    TitleAr = $"AR {topic} article {i}",
                    SummaryEn = $"A practical summary for {topic.ToLower()} topic {i}.",
                    SummaryAr = $"AR summary for {topic.ToLower()} topic {i}.",
                    ContentEn = $"Detailed educational content for {topic.ToLower()} topic {i}. Includes safe, evidence-informed tips for parents.",
                    ContentAr = $"AR detailed educational content for {topic.ToLower()} topic {i}.",
                    ImageUrl = $"https://example.com/articles/article-{i}.jpg",
                    Category = category,
                    ReadTimeMinutes = 4 + (i % 6),
                    IsGeneral = true,
                    TargetRiskLevel = null,
                    IsActive = true
                });
            }

            return articles;
        }

        private static List<Food> BuildFoods()
        {
            var baseFoods = new[]
            {
                "Mashed carrot",
                "Mashed sweet potato",
                "Banana puree",
                "Avocado mash",
                "Yogurt",
                "Oatmeal",
                "Lentil puree",
                "Mashed peas",
                "Apple puree",
                "Pumpkin mash"
            };

            var foods = new List<Food>();
            for (var i = 1; i <= 30; i++)
            {
                foods.Add(new Food
                {
                    Name = $"{baseFoods[(i - 1) % baseFoods.Length]} {i}",
                    Description = $"Nutrient-rich baby food option {i}, suitable for balanced infant nutrition based on age and tolerance.",
                    ImageUrl = $"https://example.com/foods/food-{i}.jpg",
                    Category = (FoodCategory)((i - 1) % Enum.GetValues(typeof(FoodCategory)).Length)
                });
            }

            return foods;
        }

        private static List<Vaccination> BuildVaccinations(IReadOnlyList<Child> children)
        {
            var schedule = new (string Name, int DueMonths, string AgeGroup)[]
            {
                ("BCG", 0, "Birth"),
                ("Hepatitis B - Dose 1", 0, "Birth"),
                ("OPV - Dose 1", 2, "2 Months"),
                ("DTP - Dose 1", 2, "2 Months"),
                ("Hib - Dose 1", 2, "2 Months"),
                ("OPV - Dose 2", 4, "4 Months"),
                ("DTP - Dose 2", 4, "4 Months"),
                ("Hib - Dose 2", 4, "4 Months"),
                ("MMR - Dose 1", 9, "9 Months"),
                ("Measles Booster", 12, "12 Months")
            };

            var vaccinations = new List<Vaccination>();
            for (var i = 0; i < schedule.Length; i++)
            {
                var child = children[i % children.Count];
                var dueDate = child.DateOfBirth.Date.AddMonths(schedule[i].DueMonths);

                vaccinations.Add(new Vaccination
                {
                    VaccineName = schedule[i].Name,
                    AgeGroup = schedule[i].AgeGroup,
                    DueDate = dueDate,
                    ScheduledDate = dueDate,
                    IsTaken = false,
                    Notes = "Seeded vaccination schedule",
                    ChildID = child.Id
                });
            }

            return vaccinations;
        }
    }
}
