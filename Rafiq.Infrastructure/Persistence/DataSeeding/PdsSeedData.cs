using Microsoft.EntityFrameworkCore;
using Rafiq.Domain.Entities.Medical;
using Rafiq.Domain.Entities.Medical.Surveys;
using System;

namespace Rafiq.Infrastructure.Persistence.DataSeeding
{
    public static class PdsSeedData
    {
        // Fixed GUID for the PDS survey definition (for referential integrity)
        private static readonly Guid EpdsSurveyId = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890");
        
        // Fixed date for seed data to prevent migration changes
        private static readonly DateTime SeedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public static void SeedPdsData(ModelBuilder builder)
        {
            // 1. Seed the Survey Definition
            builder.Entity<SurveyDefinition>().HasData(
                new SurveyDefinition
                {
                    Id = EpdsSurveyId,
                    TitleEn = "Postnatal Depression Scale (EPDS)",
                    TitleAr = "فحص اكتئاب ما بعد الولادة",
                    Description = "10-question screening survey for postpartum depression risk assessment",
                    IsActive = true,
                    CreatedAt = SeedDate,
                    IsDeleted = false
                }
            );

            // 2. Seed the 10 Survey Questions
            var questions = new[]
            {
                // Question 1
                new SurveyQuestion
                {
                    Id = Guid.Parse("10000000-0000-0000-0000-000000000001"),
                    SurveyDefinitionId = EpdsSurveyId,
                    QuestionTextEn = "Have you been able to laugh and see the funny side of things?",
                    QuestionTextAr = "قادرة تضحكي وتشوفي الجانب اللطيف في الأمور؟",
                    QuestionOrder = 1,
                    OptionsEnJson = "[\"As much as I always could\",\"Not quite so much now\",\"Definitely not so much now\",\"Not at all\"]",
                    OptionsArJson = "[\"زي زمان وأكتر\",\"مش زي زمان أوي\",\"لأ، الموضوع قل كتير\",\"لأ، مفيش ضحك خالص\"]",
                    IsCritical = false,
                    CreatedAt = SeedDate,
                    IsDeleted = false
                },

                // Question 2
                new SurveyQuestion
                {
                    Id = Guid.Parse("10000000-0000-0000-0000-000000000002"),
                    SurveyDefinitionId = EpdsSurveyId,
                    QuestionTextEn = "Have you looked forward with enjoyment to things?",
                    QuestionTextAr = "بتبقي متشوقة ومتحمسة للحاجات اللي بتفرحك؟",
                    QuestionOrder = 2,
                    OptionsEnJson = "[\"As much as I ever did\",\"Rather less than I used to\",\"Definitely less than I used to\",\"Hardly at all\"]",
                    OptionsArJson = "[\"زي زمان وأكتر\",\"أقل شوية عن زمان\",\"أقل بكتير عن زمان\",\"تقريباً مش بستنى حاجة تفرحني\"]",
                    IsCritical = false,
                    CreatedAt = SeedDate,
                    IsDeleted = false
                },

                // Question 3
                new SurveyQuestion
                {
                    Id = Guid.Parse("10000000-0000-0000-0000-000000000003"),
                    SurveyDefinitionId = EpdsSurveyId,
                    QuestionTextEn = "Have you blamed yourself unnecessarily when things went wrong?",
                    QuestionTextAr = "بتلومي نفسك بزيادة ومن غير لزمة لو حاجة باظت؟",
                    QuestionOrder = 3,
                    OptionsEnJson = "[\"No, not at all\",\"Not very often\",\"Yes, sometimes\",\"Yes, most of the time\"]",
                    OptionsArJson = "[\"لا، خالص\",\"مش كتير\",\"أيوه، ساعات\",\"أيوه، أغلب الوقت\"]",
                    IsCritical = false,
                    CreatedAt = SeedDate,
                    IsDeleted = false
                },

                // Question 4
                new SurveyQuestion
                {
                    Id = Guid.Parse("10000000-0000-0000-0000-000000000004"),
                    SurveyDefinitionId = EpdsSurveyId,
                    QuestionTextEn = "Have you been anxious or worried for no good reason?",
                    QuestionTextAr = "قلقانة أو شايلة الهم من غير سبب واضح؟",
                    QuestionOrder = 4,
                    OptionsEnJson = "[\"No, not at all\",\"Hardly ever\",\"Yes, sometimes\",\"Yes, very often\"]",
                    OptionsArJson = "[\"لا، خالص\",\"قليل جداً\",\"أيوه، ساعات\",\"أيوه، كتير جداً\"]",
                    IsCritical = false,
                    CreatedAt = SeedDate,
                    IsDeleted = false
                },

                // Question 5
                new SurveyQuestion
                {
                    Id = Guid.Parse("10000000-0000-0000-0000-000000000005"),
                    SurveyDefinitionId = EpdsSurveyId,
                    QuestionTextEn = "Have you felt scared or panicky for no very good reason?",
                    QuestionTextAr = "خايفة أو حاسة بـخضة ورعب من غير سبب قوي؟",
                    QuestionOrder = 5,
                    OptionsEnJson = "[\"No, not at all\",\"No, not much\",\"Yes, sometimes\",\"Yes, quite a lot\"]",
                    OptionsArJson = "[\"لا، خالص\",\"لا، مش كتير\",\"أيوه، ساعات\",\"أيوه، كتير جداً\"]",
                    IsCritical = false,
                    CreatedAt = SeedDate,
                    IsDeleted = false
                },

                // Question 6
                new SurveyQuestion
                {
                    Id = Guid.Parse("10000000-0000-0000-0000-000000000006"),
                    SurveyDefinitionId = EpdsSurveyId,
                    QuestionTextEn = "Have things been getting on top of you?",
                    QuestionTextAr = "حاسة إن الدنيا مكركبة فوق دماغك ومش ملاحقة على المسؤوليات؟",
                    QuestionOrder = 6,
                    OptionsEnJson = "[\"No, I have been coping as well as ever\",\"No, most of the time I have coped quite well\",\"Yes, sometimes I haven't been coping as well as usual\",\"Yes, most of the time I haven't been able to cope at all\"]",
                    OptionsArJson = "[\"لا، قادرة أعمل كل حاجة زي الأول\",\"لا، أغلب الوقت بعرف أتصرف كويس\",\"أيوه، ساعات مش بقدر ألاحق زي الأول\",\"أيوه، أغلب الوقت مش قادرة أعمل أي حاجة\"]",
                    IsCritical = false,
                    CreatedAt = SeedDate,
                    IsDeleted = false
                },

                // Question 7
                new SurveyQuestion
                {
                    Id = Guid.Parse("10000000-0000-0000-0000-000000000007"),
                    SurveyDefinitionId = EpdsSurveyId,
                    QuestionTextEn = "Have you been so unhappy that you have had difficulty sleeping?",
                    QuestionTextAr = "حزينة لدرجة إنك مش عارفة تنامي كويس؟",
                    QuestionOrder = 7,
                    OptionsEnJson = "[\"No, not at all\",\"Not very often\",\"Yes, sometimes\",\"Yes, most of the time\"]",
                    OptionsArJson = "[\"لا، خالص\",\"مش كتير\",\"أيوه، ساعات\",\"أيوه، أغلب الوقت\"]",
                    IsCritical = false,
                    CreatedAt = SeedDate,
                    IsDeleted = false
                },

                // Question 8
                new SurveyQuestion
                {
                    Id = Guid.Parse("10000000-0000-0000-0000-000000000008"),
                    SurveyDefinitionId = EpdsSurveyId,
                    QuestionTextEn = "Have you felt sad or miserable?",
                    QuestionTextAr = "حاسة إنك مهمومة أو مكسورة؟",
                    QuestionOrder = 8,
                    OptionsEnJson = "[\"No, not at all\",\"Not very often\",\"Yes, quite often\",\"Yes, most of the time\"]",
                    OptionsArJson = "[\"لا، خالص\",\"مش كتير\",\"أيوه، كتير\",\"أيوه، أغلب الوقت\"]",
                    IsCritical = false,
                    CreatedAt = SeedDate,
                    IsDeleted = false
                },

                // Question 9
                new SurveyQuestion
                {
                    Id = Guid.Parse("10000000-0000-0000-0000-000000000009"),
                    SurveyDefinitionId = EpdsSurveyId,
                    QuestionTextEn = "Have you been so unhappy that you have been crying?",
                    QuestionTextAr = "حزينة لدرجة إنك بتعيطي؟",
                    QuestionOrder = 9,
                    OptionsEnJson = "[\"No, never\",\"Only occasionally\",\"Yes, quite often\",\"Yes, most of the time\"]",
                    OptionsArJson = "[\"لا، خالص\",\"قليل جداً\",\"أيوه، كتير\",\"أيوه، أغلب الوقت\"]",
                    IsCritical = false,
                    CreatedAt = SeedDate,
                    IsDeleted = false
                },

                // Question 10 - CRITICAL QUESTION (Suicidal Ideation)
                new SurveyQuestion
                {
                    Id = Guid.Parse("10000000-0000-0000-0000-000000000010"),
                    SurveyDefinitionId = EpdsSurveyId,
                    QuestionTextEn = "The thought of harming myself or my baby has occurred to me:",
                    QuestionTextAr = "فكرة إنك \"تأذي نفسك او طفلك\" بتيجى على بالك؟",
                    QuestionOrder = 10,
                    OptionsEnJson = "[\"Never\",\"Hardly ever\",\"Sometimes\",\"Yes, quite often\"]",
                    OptionsArJson = "[\"لا، أبداً\",\"نادراً جداً\",\"ساعات\",\"أيوه، كتير\"]",
                    IsCritical = true, // CRITICAL: This flags suicidal ideation
                    CreatedAt = SeedDate,
                    IsDeleted = false
                }
            };

            builder.Entity<SurveyQuestion>().HasData(questions);
        }
    }
}
