using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Rafiq.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RebuildSurveySystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PostpartumSurveys");

            migrationBuilder.CreateTable(
                name: "SurveyDefinitions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TitleEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TitleAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SurveyDefinitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SurveyQuestions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SurveyDefinitionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuestionTextEn = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    QuestionTextAr = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    QuestionOrder = table.Column<int>(type: "int", nullable: false),
                    OptionsEnJson = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false),
                    OptionsArJson = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false),
                    IsCritical = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SurveyQuestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SurveyQuestions_SurveyDefinitions_SurveyDefinitionId",
                        column: x => x.SurveyDefinitionId,
                        principalTable: "SurveyDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SurveyResponses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SurveyDefinitionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MotherProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TotalScore = table.Column<int>(type: "int", nullable: false),
                    RiskLevel = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TakenDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SelectedAnswersJson = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    HasSuicidalIdeation = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SurveyResponses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SurveyResponses_MotherProfiles_MotherProfileId",
                        column: x => x.MotherProfileId,
                        principalTable: "MotherProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SurveyResponses_SurveyDefinitions_SurveyDefinitionId",
                        column: x => x.SurveyDefinitionId,
                        principalTable: "SurveyDefinitions",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "SurveyDefinitions",
                columns: new[] { "Id", "CreatedAt", "Description", "IsActive", "IsDeleted", "TitleAr", "TitleEn", "UpdatedAt" },
                values: new object[] { new Guid("a1b2c3d4-e5f6-7890-abcd-ef1234567890"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "10-question screening survey for postpartum depression risk assessment", true, false, "فحص اكتئاب ما بعد الولادة", "Postnatal Depression Scale (EPDS)", null });

            migrationBuilder.InsertData(
                table: "SurveyQuestions",
                columns: new[] { "Id", "CreatedAt", "IsDeleted", "OptionsArJson", "OptionsEnJson", "QuestionOrder", "QuestionTextAr", "QuestionTextEn", "SurveyDefinitionId", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "[\"زي زمان وأكتر\",\"مش زي زمان أوي\",\"لأ، الموضوع قل كتير\",\"لأ، مفيش ضحك خالص\"]", "[\"As much as I always could\",\"Not quite so much now\",\"Definitely not so much now\",\"Not at all\"]", 1, "قادرة تضحكي وتشوفي الجانب اللطيف في الأمور؟", "Have you been able to laugh and see the funny side of things?", new Guid("a1b2c3d4-e5f6-7890-abcd-ef1234567890"), null },
                    { new Guid("10000000-0000-0000-0000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "[\"زي زمان وأكتر\",\"أقل شوية عن زمان\",\"أقل بكتير عن زمان\",\"تقريباً مش بستنى حاجة تفرحني\"]", "[\"As much as I ever did\",\"Rather less than I used to\",\"Definitely less than I used to\",\"Hardly at all\"]", 2, "بتبقي متشوقة ومتحمسة للحاجات اللي بتفرحك؟", "Have you looked forward with enjoyment to things?", new Guid("a1b2c3d4-e5f6-7890-abcd-ef1234567890"), null },
                    { new Guid("10000000-0000-0000-0000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "[\"لا، خالص\",\"مش كتير\",\"أيوه، ساعات\",\"أيوه، أغلب الوقت\"]", "[\"No, not at all\",\"Not very often\",\"Yes, sometimes\",\"Yes, most of the time\"]", 3, "بتلومي نفسك بزيادة ومن غير لزمة لو حاجة باظت؟", "Have you blamed yourself unnecessarily when things went wrong?", new Guid("a1b2c3d4-e5f6-7890-abcd-ef1234567890"), null },
                    { new Guid("10000000-0000-0000-0000-000000000004"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "[\"لا، خالص\",\"قليل جداً\",\"أيوه، ساعات\",\"أيوه، كتير جداً\"]", "[\"No, not at all\",\"Hardly ever\",\"Yes, sometimes\",\"Yes, very often\"]", 4, "قلقانة أو شايلة الهم من غير سبب واضح؟", "Have you been anxious or worried for no good reason?", new Guid("a1b2c3d4-e5f6-7890-abcd-ef1234567890"), null },
                    { new Guid("10000000-0000-0000-0000-000000000005"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "[\"لا، خالص\",\"لا، مش كتير\",\"أيوه، ساعات\",\"أيوه، كتير جداً\"]", "[\"No, not at all\",\"No, not much\",\"Yes, sometimes\",\"Yes, quite a lot\"]", 5, "خايفة أو حاسة بـخضة ورعب من غير سبب قوي؟", "Have you felt scared or panicky for no very good reason?", new Guid("a1b2c3d4-e5f6-7890-abcd-ef1234567890"), null },
                    { new Guid("10000000-0000-0000-0000-000000000006"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "[\"لا، قادرة أعمل كل حاجة زي الأول\",\"لا، أغلب الوقت بعرف أتصرف كويس\",\"أيوه، ساعات مش بقدر ألاحق زي الأول\",\"أيوه، أغلب الوقت مش قادرة أعمل أي حاجة\"]", "[\"No, I have been coping as well as ever\",\"No, most of the time I have coped quite well\",\"Yes, sometimes I haven't been coping as well as usual\",\"Yes, most of the time I haven't been able to cope at all\"]", 6, "حاسة إن الدنيا مكركبة فوق دماغك ومش ملاحقة على المسؤوليات؟", "Have things been getting on top of you?", new Guid("a1b2c3d4-e5f6-7890-abcd-ef1234567890"), null },
                    { new Guid("10000000-0000-0000-0000-000000000007"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "[\"لا، خالص\",\"مش كتير\",\"أيوه، ساعات\",\"أيوه، أغلب الوقت\"]", "[\"No, not at all\",\"Not very often\",\"Yes, sometimes\",\"Yes, most of the time\"]", 7, "حزينة لدرجة إنك مش عارفة تنامي كويس؟", "Have you been so unhappy that you have had difficulty sleeping?", new Guid("a1b2c3d4-e5f6-7890-abcd-ef1234567890"), null },
                    { new Guid("10000000-0000-0000-0000-000000000008"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "[\"لا، خالص\",\"مش كتير\",\"أيوه، كتير\",\"أيوه، أغلب الوقت\"]", "[\"No, not at all\",\"Not very often\",\"Yes, quite often\",\"Yes, most of the time\"]", 8, "حاسة إنك مهمومة أو مكسورة؟", "Have you felt sad or miserable?", new Guid("a1b2c3d4-e5f6-7890-abcd-ef1234567890"), null },
                    { new Guid("10000000-0000-0000-0000-000000000009"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "[\"لا، خالص\",\"قليل جداً\",\"أيوه، كتير\",\"أيوه، أغلب الوقت\"]", "[\"No, never\",\"Only occasionally\",\"Yes, quite often\",\"Yes, most of the time\"]", 9, "حزينة لدرجة إنك بتعيطي؟", "Have you been so unhappy that you have been crying?", new Guid("a1b2c3d4-e5f6-7890-abcd-ef1234567890"), null }
                });

            migrationBuilder.InsertData(
                table: "SurveyQuestions",
                columns: new[] { "Id", "CreatedAt", "IsCritical", "IsDeleted", "OptionsArJson", "OptionsEnJson", "QuestionOrder", "QuestionTextAr", "QuestionTextEn", "SurveyDefinitionId", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000010"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, "[\"لا، أبداً\",\"نادراً جداً\",\"ساعات\",\"أيوه، كتير\"]", "[\"Never\",\"Hardly ever\",\"Sometimes\",\"Yes, quite often\"]", 10, "فكرة إنك \"تأذي نفسك او طفلك\" بتيجى على بالك؟", "The thought of harming myself or my baby has occurred to me:", new Guid("a1b2c3d4-e5f6-7890-abcd-ef1234567890"), null });

            migrationBuilder.CreateIndex(
                name: "IX_SurveyDefinitions_TitleEn",
                table: "SurveyDefinitions",
                column: "TitleEn",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SurveyQuestions_SurveyDefinitionId_QuestionOrder",
                table: "SurveyQuestions",
                columns: new[] { "SurveyDefinitionId", "QuestionOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SurveyResponses_MotherProfileId",
                table: "SurveyResponses",
                column: "MotherProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_SurveyResponses_SurveyDefinitionId",
                table: "SurveyResponses",
                column: "SurveyDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_SurveyResponses_TakenDate",
                table: "SurveyResponses",
                column: "TakenDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SurveyQuestions");

            migrationBuilder.DropTable(
                name: "SurveyResponses");

            migrationBuilder.DropTable(
                name: "SurveyDefinitions");

            migrationBuilder.CreateTable(
                name: "PostpartumSurveys",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MotherProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AnswersJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RiskLevel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TakenDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalScore = table.Column<int>(type: "int", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostpartumSurveys", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PostpartumSurveys_MotherProfiles_MotherProfileId",
                        column: x => x.MotherProfileId,
                        principalTable: "MotherProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PostpartumSurveys_MotherProfileId",
                table: "PostpartumSurveys",
                column: "MotherProfileId");
        }
    }
}
