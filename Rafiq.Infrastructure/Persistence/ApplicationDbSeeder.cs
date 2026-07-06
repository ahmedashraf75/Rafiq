using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rafiq.Application.Common.Authorization;
using Rafiq.Domain.Entities.General;
using Rafiq.Domain.Entities.Medical;
using Rafiq.Domain.Entities.Users;
using Rafiq.Domain.Enums;
using Rafiq.Infrastructure.Persistence;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Rafiq.Infrastructure.Persistence
{
    public static class ApplicationDbSeeder
    {
        public static async Task SeedRolesAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

            foreach (var role in RoleNames.All)
            {
                if (await roleManager.RoleExistsAsync(role))
                {
                    continue;
                }

                var result = await roleManager.CreateAsync(new IdentityRole<Guid>(role));
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to seed role '{role}': {errors}");
                }
            }
        }

        public static async Task SeedAdminUserAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

            var adminEmail = configuration["AdminSeed:Email"] ?? "admin@rafiq.com";
            var adminPassword = configuration["AdminSeed:Password"] ?? "Admin@123456";

            // Only create if no admin exists yet
            var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
            if (existingAdmin != null)
            {
                return;
            }

            var adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "Rafiq",
                LastName = "Admin",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(adminUser, adminPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to seed admin user: {errors}");
            }

            await userManager.AddToRoleAsync(adminUser, RoleNames.Admin);
        }

        // ─────────────────────────────────────────────────────────────────────────
        // EXERCISES
        // ─────────────────────────────────────────────────────────────────────────
        public static async Task SeedExercisesAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            if (await context.Exercises.AnyAsync())
            {
                return; // Already seeded
            }

            var exercises = new[]
            {
                // ── First Trimester ──────────────────────────────────────────────
                new Exercise
                {
                    Title = "Pelvic Floor Exercises (Kegels)",
                    ShortSummary = "Strengthen the muscles that support your bladder and uterus.",
                    FullDescription = "Kegel exercises involve repeatedly contracting and relaxing the pelvic floor muscles. To perform: identify your pelvic floor muscles by stopping urination midstream. Contract these muscles for 5 seconds, then relax for 5 seconds. Repeat 10–15 times per session, 3 times daily. These exercises reduce the risk of urinary incontinence, support your growing uterus, and aid postpartum recovery.",
                    TargetTrimester = Trimester.First,
                    ImageUrl = ""
                },
                new Exercise
                {
                    Title = "Gentle Walking",
                    ShortSummary = "A safe, low-impact cardiovascular exercise for all fitness levels.",
                    FullDescription = "Walking is one of the safest exercises during the first trimester. Aim for 20–30 minutes of brisk walking most days of the week. Walking improves circulation, helps manage weight gain, boosts mood, and reduces fatigue. Wear supportive shoes and avoid walking on uneven terrain. Stay hydrated and walk during cooler parts of the day to avoid overheating.",
                    TargetTrimester = Trimester.First,
                    ImageUrl = ""
                },
                new Exercise
                {
                    Title = "Prenatal Yoga – Gentle Flow",
                    ShortSummary = "Reduce stress and improve flexibility with safe pregnancy yoga.",
                    FullDescription = "Prenatal yoga in the first trimester focuses on gentle stretching, breathing exercises, and relaxation. Key poses include Cat-Cow (on hands and knees, alternate arching and rounding the spine), Child's Pose (wide-knee variation to accommodate your belly), and seated forward bends. Avoid deep twists, inversions, and lying flat on your back for extended periods. Sessions of 20–30 minutes, 3 times per week are ideal.",
                    TargetTrimester = Trimester.First,
                    ImageUrl = ""
                },
                new Exercise
                {
                    Title = "Swimming & Water Aerobics",
                    ShortSummary = "Low-impact water exercise that eases joint pressure and nausea.",
                    FullDescription = "Swimming is excellent during the first trimester because the water supports your body weight, reducing strain on joints and ligaments. Water aerobics classes designed for pregnant women are also ideal. Swim at a comfortable pace for 20–30 minutes, avoiding diving, water slides, or activities with risk of abdominal impact. Swimming can also help relieve first-trimester nausea and fatigue.",
                    TargetTrimester = Trimester.First,
                    ImageUrl = ""
                },

                // ── Second Trimester ─────────────────────────────────────────────
                new Exercise
                {
                    Title = "Prenatal Pilates",
                    ShortSummary = "Core strengthening adapted for your growing belly.",
                    FullDescription = "Prenatal Pilates focuses on strengthening the core, back, and pelvic floor while improving posture. Key exercises include: Side-lying leg lifts, seated ball squeezes, and modified planks on hands and knees. Avoid exercises that require lying flat on your back after 16 weeks. Practice 3 times per week for 30–40 minutes. Pilates helps reduce back pain, a common complaint in the second trimester as your center of gravity shifts.",
                    TargetTrimester = Trimester.Second,
                    ImageUrl = ""
                },
                new Exercise
                {
                    Title = "Squats",
                    ShortSummary = "Strengthen legs and glutes to prepare for labor.",
                    FullDescription = "Squats are one of the most beneficial exercises during pregnancy. Stand with feet shoulder-width apart. Lower yourself as if sitting into a chair, keeping your back straight and knees behind your toes. Hold for 5–10 seconds, then slowly rise. Start with 10–15 repetitions and progress to 3 sets. Squats strengthen the legs, glutes, and pelvic floor, help open the pelvis, and can aid in preparing for labor. Use a wall or chair for support if needed.",
                    TargetTrimester = Trimester.Second,
                    ImageUrl = ""
                },
                new Exercise
                {
                    Title = "Stationary Cycling",
                    ShortSummary = "Safe cardio that protects your joints and improving endurance.",
                    FullDescription = "A stationary bike provides excellent cardiovascular exercise without the risk of falls associated with outdoor cycling. Set the handlebars high enough to avoid leaning forward which can cause discomfort as your belly grows. Aim for 20–30 minutes at a moderate pace, 3–4 times per week. This exercise improves cardiovascular health, endurance, and helps manage weight gain during the second trimester.",
                    TargetTrimester = Trimester.Second,
                    ImageUrl = ""
                },
                new Exercise
                {
                    Title = "Side-Lying Hip Abduction",
                    ShortSummary = "Reduce hip pain and strengthen glutes for a more comfortable pregnancy.",
                    FullDescription = "Lie on your side with a pillow between your knees for support. Keep your bottom leg slightly bent and your top leg straight. Slowly lift your top leg about 45 degrees, hold for 2–3 seconds, then lower. Perform 15–20 repetitions on each side. This exercise strengthens the hip abductors and glutes, which helps support your growing belly and reduce the hip pain that's common in the second trimester.",
                    TargetTrimester = Trimester.Second,
                    ImageUrl = ""
                },

                // ── Third Trimester ──────────────────────────────────────────────
                new Exercise
                {
                    Title = "Pelvic Tilts",
                    ShortSummary = "Relieve back pain and prepare your pelvis for labor.",
                    FullDescription = "Pelvic tilts help strengthen the abdominal muscles and relieve lower back pain common in the third trimester. Stand with your back against a wall, knees slightly bent. Flatten your lower back against the wall by tightening your abdominal muscles and tilting your pelvis slightly forward. Hold for 5–10 seconds, then release. You can also perform this on hands and knees (Cat-Cow). Do 10–20 repetitions, 2–3 times daily.",
                    TargetTrimester = Trimester.Third,
                    ImageUrl = ""
                },
                new Exercise
                {
                    Title = "Birthing Ball Exercises",
                    ShortSummary = "Use a stability ball to encourage optimal baby positioning.",
                    FullDescription = "A birthing ball (large exercise ball) is extremely valuable in the third trimester. Key exercises: Gentle hip circles while sitting on the ball (helps the baby descend and rotate into position), pelvic rocks (rock forward and backward), and simply sitting on the ball instead of chairs to encourage proper posture and baby positioning. Spend 20–30 minutes on the ball daily. Ensure the ball is the right size — your hips should be level with or slightly higher than your knees.",
                    TargetTrimester = Trimester.Third,
                    ImageUrl = ""
                },
                new Exercise
                {
                    Title = "Prenatal Stretching",
                    ShortSummary = "Relieve tension, improve flexibility, and prepare for labor.",
                    FullDescription = "Focused stretching in the third trimester targets the areas most affected by your growing baby: hip flexors, lower back, chest, and shoulders. Key stretches: Figure-four stretch (lying on back, cross one ankle over the opposite knee), doorway chest stretch (stand in a doorway and open chest), and seated butterfly stretch (sit with soles of feet together, gently press knees toward floor). Hold each stretch for 20–30 seconds and breathe deeply. Stretch daily for best results.",
                    TargetTrimester = Trimester.Third,
                    ImageUrl = ""
                },
                new Exercise
                {
                    Title = "Modified Cat-Cow Stretch",
                    ShortSummary = "Reduce back and pelvic pain while encouraging baby positioning.",
                    FullDescription = "Start on hands and knees (tabletop position), with wrists under shoulders and knees under hips. On an inhale, let your belly drop toward the floor while lifting your head and tailbone (Cow pose). On an exhale, round your spine toward the ceiling like a cat, tucking your chin and tailbone (Cat pose). Move slowly and breathe deeply. Perform 10–15 cycles. This exercise relieves back pain, encourages baby to move into an optimal position for birth, and promotes relaxation.",
                    TargetTrimester = Trimester.Third,
                    ImageUrl = ""
                },
            };

            await context.Exercises.AddRangeAsync(exercises);
            await context.SaveChangesAsync();
        }

        // ─────────────────────────────────────────────────────────────────────────
        // FOODS
        // ─────────────────────────────────────────────────────────────────────────
        public static async Task SeedFoodsAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            if (await context.Foods.AnyAsync())
            {
                return; // Already seeded
            }

            var foods = new[]
            {
                // ── Vegetables ───────────────────────────────────────────────────
                new Food
                {
                    Name = "Spinach",
                    NameAr = "السبانخ",
                    Description = "Dark leafy green packed with iron and folate.",
                    DescriptionAr = "خضروات ورقية داكنة غنية بالحديد وحمض الفوليك.",
                    Benefits = "Rich in folate which prevents neural tube defects. High iron content supports blood production to meet increased pregnancy demands. Provides calcium for baby's bone development.",
                    BenefitsAr = "غنية بحمض الفوليك الذي يمنع عيوب الأنبوب العصبي. محتوى عالٍ من الحديد يدعم إنتاج الدم. يوفر الكالسيوم لنمو عظام الطفل.",
                    ImageUrl = "",
                    Category = FoodCategory.Vegetables,
                    RecommendedTrimester = null
                },
                new Food
                {
                    Name = "Broccoli",
                    NameAr = "البروكلي",
                    Description = "Nutrient-dense vegetable with vitamins C, K, and folate.",
                    DescriptionAr = "خضروات كثيفة المغذيات تحتوي على فيتامينات C وK وحمض الفوليك.",
                    Benefits = "Provides folate for fetal development and vitamin C to boost immunity. Rich in fiber to prevent pregnancy constipation. Contains calcium and vitamin K for bone health.",
                    BenefitsAr = "يوفر حمض الفوليك لنمو الجنين وفيتامين C لتعزيز المناعة. غني بالألياف للوقاية من الإمساك. يحتوي على الكالسيوم وفيتامين K لصحة العظام.",
                    ImageUrl = "",
                    Category = FoodCategory.Vegetables,
                    RecommendedTrimester = null
                },
                new Food
                {
                    Name = "Sweet Potatoes",
                    NameAr = "البطاطا الحلوة",
                    Description = "Rich in beta-carotene, fiber, and potassium.",
                    DescriptionAr = "غنية بالبيتا كاروتين والألياف والبوتاسيوم.",
                    Benefits = "Beta-carotene converts to vitamin A, essential for baby's organ and tissue development. High fiber content relieves constipation. Potassium helps regulate blood pressure during pregnancy.",
                    BenefitsAr = "يتحول البيتا كاروتين إلى فيتامين A الضروري لنمو أعضاء الطفل وأنسجته. محتوى الألياف العالي يخفف الإمساك. البوتاسيوم يساعد في تنظيم ضغط الدم.",
                    ImageUrl = "",
                    Category = FoodCategory.Vegetables,
                    RecommendedTrimester = null
                },
                new Food
                {
                    Name = "Bell Peppers",
                    NameAr = "الفلفل الحلو",
                    Description = "Colorful peppers loaded with vitamin C and antioxidants.",
                    DescriptionAr = "فلفل ملون غني بفيتامين C ومضادات الأكسدة.",
                    Benefits = "Exceptionally high in vitamin C which helps absorb plant-based iron from foods like spinach. Provides antioxidants that protect cells. Vitamin B6 in peppers helps reduce morning sickness in the first trimester.",
                    BenefitsAr = "عالية جداً بفيتامين C الذي يساعد على امتصاص الحديد النباتي. يوفر مضادات الأكسدة التي تحمي الخلايا. فيتامين B6 يساعد على تقليل الغثيان في الثلث الأول.",
                    ImageUrl = "",
                    Category = FoodCategory.Vegetables,
                    RecommendedTrimester = Trimester.First
                },

                // ── Proteins ─────────────────────────────────────────────────────
                new Food
                {
                    Name = "Eggs",
                    NameAr = "البيض",
                    Description = "Complete protein source with choline for brain development.",
                    DescriptionAr = "مصدر بروتين كامل مع الكولين لنمو الدماغ.",
                    Benefits = "Choline in eggs is critical for brain development and prevention of neural tube defects. Provides high-quality complete protein for building baby's tissues. Contains DHA omega-3 fatty acids important for brain and eye development.",
                    BenefitsAr = "الكولين في البيض حيوي لنمو الدماغ ومنع عيوب الأنبوب العصبي. يوفر بروتيناً كاملاً عالي الجودة لبناء أنسجة الطفل. يحتوي على أحماض DHA أوميجا 3 المهمة لنمو الدماغ والعينين.",
                    ImageUrl = "",
                    Category = FoodCategory.Proteins,
                    RecommendedTrimester = null
                },
                new Food
                {
                    Name = "Lentils",
                    NameAr = "العدس",
                    Description = "Plant-based protein rich in folate and iron.",
                    DescriptionAr = "بروتين نباتي غني بحمض الفوليك والحديد.",
                    Benefits = "Excellent source of folate, essential for preventing neural tube defects in the first trimester. High in plant-based protein for tissue growth. Rich in iron to prevent anemia and fiber to maintain digestive health.",
                    BenefitsAr = "مصدر ممتاز لحمض الفوليك الضروري لمنع عيوب الأنبوب العصبي في الثلث الأول. غني بالبروتين النباتي لنمو الأنسجة. غني بالحديد لمنع فقر الدم وبالألياف للحفاظ على صحة الجهاز الهضمي.",
                    ImageUrl = "",
                    Category = FoodCategory.Proteins,
                    RecommendedTrimester = null
                },
                new Food
                {
                    Name = "Salmon",
                    NameAr = "السلمون",
                    Description = "Fatty fish rich in DHA omega-3 and high-quality protein.",
                    DescriptionAr = "سمك دهني غني بأحماض DHA أوميجا 3 والبروتين عالي الجودة.",
                    Benefits = "DHA omega-3 is essential for baby's brain and eye development, especially in the second and third trimesters. Rich in vitamin D which supports calcium absorption for bone development. High protein content supports baby's growth. Low in mercury compared to other fish.",
                    BenefitsAr = "أحماض DHA أوميجا 3 ضرورية لتطور دماغ وعيون الطفل خاصة في الثلثين الثاني والثالث. غني بفيتامين D الذي يدعم امتصاص الكالسيوم. البروتين العالي يدعم نمو الطفل. منخفض الزئبق مقارنة بالأسماك الأخرى.",
                    ImageUrl = "",
                    Category = FoodCategory.Proteins,
                    RecommendedTrimester = Trimester.Second
                },
                new Food
                {
                    Name = "Chickpeas",
                    NameAr = "الحمص",
                    Description = "Fiber-rich legume with protein, iron, and folate.",
                    DescriptionAr = "بقوليات غنية بالألياف والبروتين والحديد وحمض الفوليك.",
                    Benefits = "Provides protein and folate essential for fetal development. High fiber content prevents constipation which is common throughout pregnancy. Good source of iron and zinc. Magnesium in chickpeas helps reduce leg cramps common in the third trimester.",
                    BenefitsAr = "يوفر البروتين وحمض الفوليك الضروريين لنمو الجنين. محتوى الألياف العالي يمنع الإمساك. مصدر جيد للحديد والزنك. المغنيسيوم في الحمص يساعد على تقليل تشنجات الساق الشائعة في الثلث الثالث.",
                    ImageUrl = "",
                    Category = FoodCategory.Proteins,
                    RecommendedTrimester = Trimester.Third
                },

                // ── Fruits ───────────────────────────────────────────────────────
                new Food
                {
                    Name = "Avocado",
                    NameAr = "الأفوكادو",
                    Description = "Healthy fat-rich fruit with folate, potassium, and vitamin K.",
                    DescriptionAr = "فاكهة غنية بالدهون الصحية وحمض الفوليك والبوتاسيوم وفيتامين K.",
                    Benefits = "Rich in folate, critical for neural tube development in the first trimester. Healthy monounsaturated fats support baby's brain development. High potassium (more than bananas) reduces leg cramps. Vitamin K supports bone health.",
                    BenefitsAr = "غني بحمض الفوليك الحيوي لنمو الأنبوب العصبي في الثلث الأول. الدهون الصحية تدعم نمو دماغ الطفل. البوتاسيوم العالي يقلل تشنجات الساق. فيتامين K يدعم صحة العظام.",
                    ImageUrl = "",
                    Category = FoodCategory.Fruits,
                    RecommendedTrimester = null
                },
                new Food
                {
                    Name = "Bananas",
                    NameAr = "الموز",
                    Description = "Potassium-rich fruit that helps with nausea and energy.",
                    DescriptionAr = "فاكهة غنية بالبوتاسيوم تساعد على تخفيف الغثيان وتوفير الطاقة.",
                    Benefits = "Vitamin B6 in bananas helps relieve morning sickness and nausea in the first trimester. High potassium content reduces leg cramps and maintains blood pressure. Easy to digest and gentle on the stomach. Provides quick energy when fatigue strikes.",
                    BenefitsAr = "فيتامين B6 في الموز يساعد على تخفيف الغثيان الصباحي في الثلث الأول. البوتاسيوم العالي يقلل تشنجات الساق ويحافظ على ضغط الدم. سهل الهضم ولطيف على المعدة. يوفر طاقة سريعة عند الشعور بالتعب.",
                    ImageUrl = "",
                    Category = FoodCategory.Fruits,
                    RecommendedTrimester = Trimester.First
                },
                new Food
                {
                    Name = "Oranges",
                    NameAr = "البرتقال",
                    Description = "Vitamin C powerhouse that boosts immunity and iron absorption.",
                    DescriptionAr = "مصدر قوي لفيتامين C يعزز المناعة وامتصاص الحديد.",
                    Benefits = "High vitamin C boosts immunity and helps absorb iron from plant sources. Contains folate for fetal development. High water content helps maintain hydration which is crucial during pregnancy. Provides fiber for digestive health.",
                    BenefitsAr = "فيتامين C العالي يعزز المناعة ويساعد على امتصاص الحديد من المصادر النباتية. يحتوي على حمض الفوليك لنمو الجنين. المحتوى العالي من الماء يساعد في الحفاظ على الترطيب. يوفر الألياف لصحة الجهاز الهضمي.",
                    ImageUrl = "",
                    Category = FoodCategory.Fruits,
                    RecommendedTrimester = null
                },
                new Food
                {
                    Name = "Mangoes",
                    NameAr = "المانجو",
                    Description = "Tropical fruit packed with vitamins A and C.",
                    DescriptionAr = "فاكهة استوائية مليئة بفيتامين A وC.",
                    Benefits = "Exceptional source of vitamins A and C, both critical for immune function and fetal development. Provides folate and vitamin B6. Natural sugars provide energy during fatigue. Digestive enzymes help with pregnancy-related digestive issues. High in potassium for blood pressure control.",
                    BenefitsAr = "مصدر استثنائي لفيتامين A وC، كلاهما حيوي لوظيفة المناعة ونمو الجنين. يوفر حمض الفوليك وفيتامين B6. السكريات الطبيعية توفر الطاقة أثناء التعب. إنزيمات الهضم تساعد في مشاكل الهضم المرتبطة بالحمل.",
                    ImageUrl = "",
                    Category = FoodCategory.Fruits,
                    RecommendedTrimester = null
                },

                // ── Dairy ────────────────────────────────────────────────────────
                new Food
                {
                    Name = "Greek Yogurt",
                    NameAr = "الزبادي اليوناني",
                    Description = "Protein and calcium-rich probiotic food.",
                    DescriptionAr = "طعام بروبيوتيك غني بالبروتين والكالسيوم.",
                    Benefits = "Higher protein and calcium content than regular yogurt. Probiotics support gut health and may reduce risk of group B streptococcus infection. Calcium is critical for baby's bone and teeth development. Iodine supports thyroid function and baby's brain development.",
                    BenefitsAr = "محتوى بروتين وكالسيوم أعلى من الزبادي العادي. البروبيوتيك يدعم صحة الأمعاء وقد يقلل من خطر عدوى المجموعة B من العقديات. الكالسيوم حيوي لنمو عظام وأسنان الطفل. اليود يدعم وظيفة الغدة الدرقية ونمو دماغ الطفل.",
                    ImageUrl = "",
                    Category = FoodCategory.Dairy,
                    RecommendedTrimester = null
                },
                new Food
                {
                    Name = "Milk",
                    NameAr = "الحليب",
                    Description = "Essential source of calcium, vitamin D, and phosphorus.",
                    DescriptionAr = "مصدر أساسي للكالسيوم وفيتامين D والفوسفور.",
                    Benefits = "Calcium and vitamin D in milk work together to build baby's bones and teeth. Provides complete protein with all essential amino acids. Iodine supports baby's brain and nervous system development. Phosphorus strengthens baby's skeleton. Essential throughout all trimesters.",
                    BenefitsAr = "الكالسيوم وفيتامين D في الحليب يعملان معاً لبناء عظام وأسنان الطفل. يوفر بروتيناً كاملاً بجميع الأحماض الأمينية الأساسية. اليود يدعم نمو دماغ وجهاز عصبي الطفل. الفوسفور يقوي هيكل الطفل. ضروري طوال فترات الحمل الثلاث.",
                    ImageUrl = "",
                    Category = FoodCategory.Dairy,
                    RecommendedTrimester = null
                },
                new Food
                {
                    Name = "Cheese (Pasteurized)",
                    NameAr = "الجبن (المبستر)",
                    Description = "Calcium and protein-rich dairy, safe when pasteurized.",
                    DescriptionAr = "منتج ألبان غني بالكالسيوم والبروتين، آمن عند بسترته.",
                    Benefits = "Rich source of calcium for baby's bone development. Provides high-quality protein for baby's growth. Contains vitamin B12 essential for brain development. Phosphorus and zinc support overall fetal development. Note: Always choose pasteurized varieties — avoid soft cheeses like brie, camembert, and blue cheese.",
                    BenefitsAr = "مصدر غني بالكالسيوم لنمو عظام الطفل. يوفر بروتيناً عالي الجودة لنمو الطفل. يحتوي على فيتامين B12 الضروري لنمو الدماغ. الفوسفور والزنك يدعمان النمو الكلي للجنين. ملاحظة: اختاري دائماً الأنواع المبسترة وتجنبي الجبن الطري.",
                    ImageUrl = "",
                    Category = FoodCategory.Dairy,
                    RecommendedTrimester = Trimester.Second
                },
                new Food
                {
                    Name = "Fortified Plant Milk",
                    NameAr = "حليب النبات المدعم",
                    Description = "Dairy alternative fortified with calcium, vitamin D, and B12.",
                    DescriptionAr = "بديل الألبان المدعم بالكالسيوم وفيتامين D وB12.",
                    Benefits = "Ideal for mothers who are lactose intolerant or following a plant-based diet. Fortified with calcium and vitamin D equivalent to cow's milk. Provides vitamin B12 which can be deficient in plant-based diets. Look for varieties fortified with iodine for thyroid and brain support. Choose unsweetened versions to avoid excess sugar.",
                    BenefitsAr = "مثالي للأمهات المصابات بعدم تحمل اللاكتوز أو اتباع نظام غذائي نباتي. مدعم بالكالسيوم وفيتامين D يعادل حليب البقر. يوفر فيتامين B12 الذي قد يكون ناقصاً في الأنظمة النباتية. ابحثي عن أنواع مدعمة باليود. اختاري الأنواع غير المحلاة لتجنب السكر الزائد.",
                    ImageUrl = "",
                    Category = FoodCategory.Dairy,
                    RecommendedTrimester = null
                }
            };

            await context.Foods.AddRangeAsync(foods);
            await context.SaveChangesAsync();
        }

        // ─────────────────────────────────────────────────────────────────────────
        // ARTICLES
        // ─────────────────────────────────────────────────────────────────────────
        public static async Task SeedArticlesAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            if (await context.Articles.AnyAsync(a => a.IsPregnancyArticle))
            {
                return; // Already seeded
            }

            var articles = new[]
            {
                // ── First Trimester Articles ─────────────────────────────────────
                new Article
                {
                    TitleEn = "Nutrition Essentials in Your First Trimester",
                    TitleAr = "أساسيات التغذية في الثلث الأول من الحمل",
                    SummaryEn = "Learn which key nutrients your baby needs most in the first 12 weeks and how to get them through diet.",
                    SummaryAr = "تعرفي على المغذيات الرئيسية التي يحتاجها طفلك أكثر في الأسابيع الـ12 الأولى وكيفية الحصول عليها من خلال النظام الغذائي.",
                    ContentEn = "The first trimester is when your baby's most critical organs form. Folate (found in leafy greens, legumes, and fortified cereals) is the most important nutrient — it prevents neural tube defects that occur in the first 28 days of pregnancy, often before you even know you are pregnant. The recommended daily amount is 600 mcg. Iron supports the dramatic increase in blood volume — your body produces 50% more blood during pregnancy. Good sources include lentils, spinach, lean red meat, and fortified cereals. Pair iron-rich foods with vitamin C to improve absorption. Calcium and Vitamin D work together to build your baby's bones and teeth. Dairy products, fortified plant milks, and leafy greens are excellent sources. Omega-3 DHA is essential for your baby's brain and eye development. Include fatty fish (like salmon), walnuts, and flaxseeds in your diet. Managing first-trimester nausea: Eat small, frequent meals every 2-3 hours. Keep crackers by your bed. Avoid spicy and fatty foods. Ginger tea can help. Stay hydrated with small sips throughout the day.",
                    ContentAr = "الثلث الأول هو الوقت الذي تتشكل فيه الأعضاء الأكثر أهمية لطفلك. حمض الفوليك (الموجود في الخضروات الورقية والبقوليات والحبوب المدعمة) هو المغذي الأهم — فهو يمنع عيوب الأنبوب العصبي التي تحدث في أول 28 يوم من الحمل. الكمية اليومية الموصى بها 600 ميكروجرام. الحديد يدعم الزيادة الدراماتيكية في حجم الدم — جسمك ينتج 50% دماً أكثر خلال الحمل. مصادر جيدة تشمل العدس والسبانخ واللحوم الحمراء الخالية من الدهون. اقرني الأطعمة الغنية بالحديد مع فيتامين C لتحسين الامتصاص. الكالسيوم وفيتامين D يعملان معاً لبناء عظام وأسنان طفلك. أوميجا 3 DHA ضرورية لنمو دماغ وعيني طفلك. للتعامل مع غثيان الثلث الأول: تناولي وجبات صغيرة كل 2-3 ساعات، ضعي البسكويت المالح بجانب سريرك، تجنبي الأطعمة الحارة والدسمة، شاي الزنجبيل يمكن أن يساعد.",
                    ImageUrl = "",
                    Category = "Nutrition",
                    ReadTimeMinutes = 6,
                    IsGeneral = true,
                    IsPregnancyArticle = true,
                    TargetTrimester = Trimester.First,
                    IsActive = true
                },
                new Article
                {
                    TitleEn = "Understanding Morning Sickness: What Helps and What Doesn't",
                    TitleAr = "فهم الغثيان الصباحي: ما يساعد وما لا يساعد",
                    SummaryEn = "Practical strategies to manage nausea and vomiting in early pregnancy.",
                    SummaryAr = "استراتيجيات عملية لإدارة الغثيان والقيء في الحمل المبكر.",
                    ContentEn = "Morning sickness affects up to 80% of pregnant women, and contrary to its name, it can occur at any time of day. It typically begins around week 6 and improves by week 12-14. What helps: Eating before getting out of bed — keep dry crackers on your nightstand. Small, frequent meals prevent an empty stomach which worsens nausea. Ginger in all forms (tea, candy, supplements) has been shown in studies to reduce nausea. Vitamin B6 (25mg, 3 times daily) is a safe, effective treatment — talk to your doctor first. Acupressure wristbands (P6 point) provide relief for some women. Cold foods may be better tolerated than hot foods as they produce less aroma. Staying hydrated is critical — try ice chips, cold water, or diluted fruit juice. Avoid triggers: strong smells, spicy foods, fatty foods, and an empty stomach. When to call your doctor: If you cannot keep fluids down for 24 hours, you are experiencing severe vomiting (Hyperemesis Gravidarum — a medical condition requiring treatment), you are losing weight, or you feel dizzy when standing.",
                    ContentAr = "الغثيان الصباحي يؤثر على ما يصل إلى 80% من الحوامل، وعلى عكس اسمه يمكن أن يحدث في أي وقت من اليوم. يبدأ عادةً حول الأسبوع السادس ويتحسن بحلول الأسبوع 12-14. ما يساعد: الأكل قبل النهوض من السرير، الوجبات الصغيرة والمتكررة تمنع المعدة الفارغة، الزنجبيل بجميع أشكاله أثبتت الدراسات أنه يقلل الغثيان، فيتامين B6 (25 ملجم 3 مرات يومياً) علاج آمن وفعال. الأطعمة الباردة قد تتحملينها أفضل من الساخنة. ابقي رطبة. متى تتصلين بطبيبك: إذا لم تستطيعي إبقاء السوائل أكثر من 24 ساعة، أو كنت تعانين من قيء شديد (فرط القيء الحملي).",
                    ImageUrl = "",
                    Category = "Wellness",
                    ReadTimeMinutes = 5,
                    IsGeneral = true,
                    IsPregnancyArticle = true,
                    TargetTrimester = Trimester.First,
                    IsActive = true
                },
                new Article
                {
                    TitleEn = "Safe Exercise in the First Trimester",
                    TitleAr = "التمارين الآمنة في الثلث الأول من الحمل",
                    SummaryEn = "How to stay active safely while your body adjusts to early pregnancy.",
                    SummaryAr = "كيف تبقين نشيطة بأمان بينما يتكيف جسمك مع الحمل المبكر.",
                    ContentEn = "Exercise during the first trimester is safe and beneficial for most women, but it is important to listen to your body as fatigue and nausea are common. Benefits of exercise in pregnancy: Reduces back pain, constipation, and swelling. Decreases risk of gestational diabetes and preeclampsia. Improves mood and energy levels. Helps you sleep better. May reduce labor time and complications. Safe exercises in the first trimester: Walking (30 minutes most days), Swimming, Prenatal yoga, Low-impact aerobics, Cycling on a stationary bike, Light strength training. Exercises to avoid: High-impact activities with fall risk (skiing, horseback riding), Contact sports, Exercises lying flat on your back after the first trimester, Hot yoga or exercising in extreme heat, Heavy weightlifting. Warning signs to stop and see your doctor: Chest pain or shortness of breath, Heavy bleeding, Dizziness or feeling faint, Painful contractions, Severe headache, Calf pain or swelling. The general guideline is the 'talk test' — you should be able to hold a conversation during exercise.",
                    ContentAr = "التمارين خلال الثلث الأول آمنة ومفيدة لمعظم النساء، لكن من المهم الاستماع لجسمك. فوائد التمرين خلال الحمل: تقليل آلام الظهر والإمساك والتورم، تقليل خطر سكري الحمل وتسمم الحمل، تحسين المزاج ومستويات الطاقة، النوم أفضل. التمارين الآمنة في الثلث الأول: المشي (30 دقيقة معظم الأيام)، السباحة، اليوجا قبل الولادة، التمارين الهوائية منخفضة التأثير، ركوب الدراجة الثابتة، تمارين القوة الخفيفة. تمارين يجب تجنبها: الأنشطة عالية التأثير مع خطر السقوط، الرياضات التلامسية، اليوجا الساخنة، رفع الأثقال الثقيلة.",
                    ImageUrl = "",
                    Category = "Exercise",
                    ReadTimeMinutes = 7,
                    IsGeneral = true,
                    IsPregnancyArticle = true,
                    TargetTrimester = Trimester.First,
                    IsActive = true
                },

                // ── Second Trimester Articles ────────────────────────────────────
                new Article
                {
                    TitleEn = "Your Body in the Second Trimester: What to Expect",
                    TitleAr = "جسمك في الثلث الثاني: ماذا تتوقعين",
                    SummaryEn = "The changes happening to your body as your pregnancy becomes more visible and you start feeling your baby move.",
                    SummaryAr = "التغييرات التي تحدث لجسمك مع أصبح حملك أكثر وضوحاً وبدأت تشعرين بحركة طفلك.",
                    ContentEn = "The second trimester (weeks 13-26) is often called the 'honeymoon phase' of pregnancy. For many women, nausea subsides, energy returns, and the risk of miscarriage decreases significantly. Body changes to expect: Baby bump becomes visible as your uterus grows above your belly button. You may feel baby's first movements (quickening) between weeks 16-25, typically earlier for second-time mothers. Skin changes including the linea nigra (dark line down the abdomen), melasma (dark patches on face), and stretch marks may appear. Braxton Hicks contractions — practice contractions that are irregular and mild. Your heart works 40-50% harder than before pregnancy to support increased blood volume. Nasal congestion and occasional nosebleeds due to increased blood flow. Round ligament pain — sharp pains on one or both sides of the abdomen as ligaments stretch. Back pain becomes more common as your center of gravity shifts. Leg cramps, especially at night. Mental health: The second trimester often brings relief from early pregnancy anxiety. However, prenatal anxiety and depression are common and should be discussed with your healthcare provider if you experience persistent low mood, excessive worry, or difficulty functioning.",
                    ContentAr = "يُسمى الثلث الثاني (الأسابيع 13-26) في كثير من الأحيان بـ 'شهر العسل' في الحمل. بالنسبة للعديد من النساء، يتراجع الغثيان، وتعود الطاقة، وتنخفض بشكل ملحوظ مخاطر الإجهاض. التغييرات الجسدية المتوقعة: يصبح بطن الأم مرئياً، قد تشعرين بأول حركات للطفل بين الأسبوعين 16-25، تغييرات الجلد مثل الخط الداكن والكلف وعلامات التمدد، تقلصات برابكستون هيكس (تقلصات تدريبية). الصحة النفسية: الثلث الثاني يجلب في الغالب ارتياحاً من قلق الحمل المبكر، ومع ذلك القلق والاكتئاب السابق للولادة شائعان.",
                    ImageUrl = "",
                    Category = "Wellness",
                    ReadTimeMinutes = 8,
                    IsGeneral = true,
                    IsPregnancyArticle = true,
                    TargetTrimester = Trimester.Second,
                    IsActive = true
                },
                new Article
                {
                    TitleEn = "Bonding with Your Baby Before Birth",
                    TitleAr = "الارتباط بطفلك قبل الولادة",
                    SummaryEn = "Simple and meaningful ways to connect with your baby during the second and third trimesters.",
                    SummaryAr = "طرق بسيطة وهادفة للتواصل مع طفلك خلال الثلثين الثاني والثالث.",
                    ContentEn = "Prenatal bonding — connecting with your baby before birth — has been shown to have long-lasting benefits for both mother and child. Research suggests that babies can hear from around week 18, and their ability to recognize voices develops significantly by week 28-30. Ways to bond with your baby: Talk to your baby — read aloud, sing, or simply narrate your day. Your baby recognizes your voice above all others. Play music — classical music is popular, but your baby will respond to music you enjoy. Gentle belly rubs — respond to your baby's movements with gentle touches. Keep a pregnancy journal to document your thoughts and feelings. Involve your partner — encourage them to talk to and touch your belly. Choose baby names together. Start a pregnancy tradition — like weekly photos or letters to your baby. Meditation and mindfulness — spending quiet time focusing on your growing baby deepens the connection. The research: Babies born to mothers who regularly talked to them in the womb can recognize their mother's voice immediately after birth. Prenatal bonding also reduces maternal anxiety and improves postpartum bonding.",
                    ContentAr = "الارتباط قبل الولادة — التواصل مع طفلك قبل الولادة — ثبت أن له فوائد طويلة الأمد لكلا الأم والطفل. تشير الأبحاث إلى أن الأطفال يمكنهم السماع من حوالي الأسبوع 18، وقدرتهم على التعرف على الأصوات تتطور بشكل كبير بحلول الأسبوع 28-30. طرق الارتباط بطفلك: تحدثي مع طفلك — اقرأي بصوت عالٍ أو غنّي. العب موسيقى. تدليك البطن برفق. احتفظي بمجلة حمل. أشركي شريكك. التأمل والوعي الكامل — قضاء وقت هادئ يركز على طفلك النامي يعمق الروابط.",
                    ImageUrl = "",
                    Category = "Mental Health",
                    ReadTimeMinutes = 6,
                    IsGeneral = true,
                    IsPregnancyArticle = true,
                    TargetTrimester = Trimester.Second,
                    IsActive = true
                },
                new Article
                {
                    TitleEn = "Managing Gestational Diabetes: Diet and Lifestyle Tips",
                    TitleAr = "إدارة سكري الحمل: نصائح النظام الغذائي ونمط الحياة",
                    SummaryEn = "A practical guide for mothers diagnosed with gestational diabetes on managing blood sugar through diet and exercise.",
                    SummaryAr = "دليل عملي للأمهات المصابات بسكري الحمل لإدارة نسبة السكر في الدم من خلال النظام الغذائي والتمارين.",
                    ContentEn = "Gestational diabetes (GD) affects about 10% of pregnancies and is diagnosed through a glucose tolerance test typically done between weeks 24-28. With proper management, most women with GD have healthy pregnancies and babies. Dietary management: The goal is stable blood sugar — avoid large portions of simple carbohydrates. Choose complex carbohydrates (whole grains, legumes, vegetables) over simple ones (white bread, sweets, sugary drinks). Balance every meal with protein and healthy fats to slow glucose absorption. Eat 3 small meals and 2-3 snacks daily. Avoid skipping meals. Monitor carbohydrate portions — typically 30-45g per meal and 15-30g per snack. High-fiber foods slow sugar absorption. Sample blood sugar goals (consult your doctor for personal targets): Fasting: under 95 mg/dL, 1 hour after meals: under 140 mg/dL. Exercise: walking for 10-15 minutes after each meal is one of the most effective ways to lower post-meal blood sugar. Aim for 30 minutes of moderate exercise daily. Monitoring: Test blood sugar 4 times daily (fasting + after each meal) as instructed. Medication: If diet and exercise are insufficient, insulin or metformin may be needed — both are safe in pregnancy.",
                    ContentAr = "يؤثر سكري الحمل على حوالي 10% من حالات الحمل ويُشخَّص من خلال اختبار تحمل الجلوكوز بين الأسبوعين 24-28. مع الإدارة السليمة، تمر معظم الأمهات بحمل صحي. الإدارة الغذائية: الهدف هو استقرار نسبة السكر في الدم. اختاري الكربوهيدرات المعقدة على البسيطة. وازني كل وجبة مع البروتين والدهون الصحية. تناولي 3 وجبات صغيرة و2-3 وجبات خفيفة يومياً. التمارين: المشي 10-15 دقيقة بعد كل وجبة من أكثر الطرق فعالية لخفض سكر الدم بعد الوجبة.",
                    ImageUrl = "",
                    Category = "Nutrition",
                    ReadTimeMinutes = 9,
                    IsGeneral = false,
                    IsPregnancyArticle = true,
                    TargetTrimester = Trimester.Second,
                    IsActive = true
                },

                // ── Third Trimester Articles ─────────────────────────────────────
                new Article
                {
                    TitleEn = "Preparing for Labor: Signs to Watch For",
                    TitleAr = "الاستعداد للولادة: العلامات التي يجب مراقبتها",
                    SummaryEn = "Learn how to distinguish true labor from false labor, and know when to head to the hospital.",
                    SummaryAr = "تعلمي كيفية التمييز بين المخاض الحقيقي والزائف، واعرفي متى تتوجهين إلى المستشفى.",
                    ContentEn = "In the final weeks of pregnancy, your body undergoes many changes to prepare for labor. Understanding the signs helps you know when to contact your healthcare provider and when to go to the hospital. Signs labor is approaching (days to weeks away): Lightening — baby drops lower into your pelvis. Increased pelvic pressure. Cervical changes — your cervix begins to dilate and efface (thin out). Loss of mucus plug — thick discharge that may be blood-tinged. Increase in Braxton Hicks contractions. Nesting instinct — sudden burst of energy to prepare your home. True labor signs (time to call your doctor): Regular contractions that increase in frequency and intensity (the 5-1-1 rule: contractions 5 minutes apart, lasting 1 minute, for 1 hour). Contractions that do not stop when you change position or walk. Water breaking — a gush or constant trickle of fluid. Go to hospital immediately if: Water breaks and fluid is green or brown (meconium), Severe or constant abdominal pain, Heavy bleeding (more than a period), Decreased or absent baby movements, Signs of preeclampsia (severe headache, vision changes, sudden swelling). Braxton Hicks vs True Labor: Braxton Hicks are irregular, don't increase in intensity, and stop with hydration, rest, or position change.",
                    ContentAr = "في الأسابيع الأخيرة من الحمل، يمر جسمك بتغييرات كثيرة للاستعداد للولادة. علامات اقتراب المخاض (أيام إلى أسابيع): نزول الطفل أكثر في حوضك، تغييرات عنق الرحم، فقدان السدادة المخاطية، زيادة تقلصات برابكستون هيكس، غريزة التعشيش. علامات المخاض الحقيقي (وقت الاتصال بطبيبك): تقلصات منتظمة تزداد بالتكرار والشدة (قاعدة 5-1-1)، كسر مائي. اذهبي إلى المستشفى فوراً إذا: كان الماء بلون أخضر أو بني، ألم بطني شديد ومستمر، نزيف حاد، تراجع حركات الطفل، أعراض تسمم الحمل.",
                    ImageUrl = "",
                    Category = "Labor",
                    ReadTimeMinutes = 8,
                    IsGeneral = true,
                    IsPregnancyArticle = true,
                    TargetTrimester = Trimester.Third,
                    IsActive = true
                },
                new Article
                {
                    TitleEn = "Breastfeeding: How to Prepare Before Birth",
                    TitleAr = "الرضاعة الطبيعية: كيفية التحضير قبل الولادة",
                    SummaryEn = "Everything you need to know to prepare for breastfeeding while still pregnant.",
                    SummaryAr = "كل ما تحتاجين معرفته للاستعداد للرضاعة الطبيعية أثناء الحمل.",
                    ContentEn = "The third trimester is the ideal time to prepare for breastfeeding. Your body is already preparing — from about week 16, your breasts can produce colostrum (the first milk), rich in antibodies and nutrients. Preparing during pregnancy: Learn the basics — understand how breastfeeding works, what a good latch looks like, and common challenges. Take a breastfeeding class or watch reputable videos. Connect with a lactation consultant before birth — ask your hospital about resources. Gather supplies: nursing bras (buy one or two that fit at 36 weeks), breast pads, nipple cream (lanolin), a breast pump (often covered by insurance). Prepare your nipples — no need for harsh conditioning; wearing cotton and gentle handling is sufficient. Colostrum collection (if your doctor recommends): From 36 weeks, some doctors recommend hand-expressing colostrum into syringes to store in case baby needs extra nutrition after birth. Discuss this with your healthcare provider. Talk to your partner about how they can support you during breastfeeding. Plan your feeding area — a comfortable chair, water bottle, snacks, phone charger, and burp cloths nearby. Set realistic expectations: breastfeeding has a learning curve. It is normal for it to feel difficult at first. Seek help early rather than suffering through pain or difficulty.",
                    ContentAr = "الثلث الثالث هو الوقت المثالي للاستعداد للرضاعة الطبيعية. جسمك يستعد بالفعل — من حوالي الأسبوع 16، يمكن لثدييك إنتاج اللبأ (الحليب الأول) الغني بالأجسام المضادة والمغذيات. الاستعداد خلال الحمل: تعلمي الأساسيات وما يبدو عليه الالتقام الصحيح والتحديات الشائعة. احضري درس رضاعة. اجمعي اللوازم: حمالات صدر للرضاعة، وسادات الثدي، كريم الحلمة، مضخة الثدي. حديثي مع شريكك حول كيفية دعمك. ضعي توقعات واقعية: للرضاعة الطبيعية منحنى تعلم وهو أمر طبيعي أن يكون صعباً في البداية.",
                    ImageUrl = "",
                    Category = "Baby Care",
                    ReadTimeMinutes = 7,
                    IsGeneral = true,
                    IsPregnancyArticle = true,
                    TargetTrimester = Trimester.Third,
                    IsActive = true
                },
                new Article
                {
                    TitleEn = "Coping with Third Trimester Discomforts",
                    TitleAr = "التعامل مع انزعاجات الثلث الثالث",
                    SummaryEn = "Practical relief strategies for the most common discomforts in the final weeks of pregnancy.",
                    SummaryAr = "استراتيجيات إغاثة عملية لأكثر الانزعاجات شيوعاً في الأسابيع الأخيرة من الحمل.",
                    ContentEn = "The third trimester brings significant discomforts as your baby rapidly grows and your body prepares for birth. Back pain: Use a pregnancy support belt. Sleep with a pillow between your knees. Gentle exercise (swimming, walking, prenatal yoga) provides significant relief. Apply heat or ice packs. A pregnancy massage may help. Heartburn and acid reflux: Eat small, frequent meals. Avoid lying down within 2 hours of eating. Sleep with your upper body elevated. Avoid trigger foods (spicy, acidic, fatty, caffeine). Swelling (edema): Elevate your feet when resting. Avoid standing for long periods. Reduce sodium intake. Wear compression stockings. Stay hydrated (drinking more actually reduces swelling by flushing sodium). Shortness of breath: Normal as baby pushes against your diaphragm. Sleep propped up with pillows. Slow down and give yourself permission to rest. Frequent urination: Limit fluids before bed. Lean forward when urinating to fully empty bladder. Kegel exercises help with bladder control. Insomnia: Use a pregnancy pillow. Establish a bedtime routine. Avoid screens 1 hour before bed. Leg cramps: Stretch calf muscles before bed (flex foot, not toes). Ensure adequate calcium and magnesium. Hydrate well. When to call your doctor: Severe sudden headache, vision changes, facial swelling (preeclampsia signs), painful contractions before 37 weeks, decreased baby movement, fever above 38°C.",
                    ContentAr = "الثلث الثالث يجلب انزعاجات كبيرة بينما ينمو طفلك بسرعة. آلام الظهر: استخدمي حزام دعم الحمل، نامي مع وسادة بين ركبتيك، تمارين خفيفة. الحرقة وارتجاع الحمض: وجبات صغيرة ومتكررة، لا ترقدي بعد الأكل بساعتين. التورم: ارفعي قدميك عند الراحة، تجنبي الوقوف طويلاً، ابقي رطبة. ضيق التنفس: طبيعي مع ضغط الطفل على الحجاب الحاجز. كثرة التبول: حدّي السوائل قبل النوم، تمرينات كيجل. الأرق: استخدمي وسادة الحمل. تشنجات الساق: مدي عضلات الساق قبل النوم. متى تتصلين بطبيبك: صداع شديد مفاجئ، تغييرات الرؤية، تورم الوجه، تقلصات مؤلمة قبل 37 أسبوعاً.",
                    ImageUrl = "",
                    Category = "Wellness",
                    ReadTimeMinutes = 8,
                    IsGeneral = true,
                    IsPregnancyArticle = true,
                    TargetTrimester = Trimester.Third,
                    IsActive = true
                }
            };

            await context.Articles.AddRangeAsync(articles);
            await context.SaveChangesAsync();
        }
    }
}
