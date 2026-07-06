using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.Common.Authorization;
using Rafiq.Application.Services.Auth;
using Rafiq.Application.Services.Community;
using Rafiq.Application.Services.Foods;
using Rafiq.Application.Services.General;
using Rafiq.Application.Services.Medical;
using Rafiq.Application.Services.Users;
using Rafiq.Application.Services;
using Rafiq.Application.Settings;
using Rafiq.Application.Validators.Medical;
using Rafiq.Domain.Entities.Users;
using Rafiq.Infrastructure;
using Rafiq.Infrastructure.ExternalServices;
using Rafiq.Infrastructure.Persistence;
using Rafiq.Infrastructure.Repositories;
using System.Text;


var builder = WebApplication.CreateBuilder(args);
var jwtSettings = ResolveJwtSettings(builder.Configuration);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<
    SubmitPostpartumSurveyDtoValidator>();
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    var useInMemoryDatabase = builder.Configuration.GetValue<bool>("Testing:UseInMemoryDatabase");

    if (useInMemoryDatabase)
    {
        options.UseInMemoryDatabase("RafiqTestDb");
    }
    else
    {
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    }
});

builder.Services.Configure<JwtSettings>(options =>
{
    options.Key = jwtSettings.Key;
    options.Issuer = jwtSettings.Issuer;
    options.Audience = jwtSettings.Audience;
    options.DurationInMinutes = jwtSettings.DurationInMinutes;
    options.RefreshTokenExpirationDays = jwtSettings.RefreshTokenExpirationDays;
});
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.Configure<OtpSettings>(options =>
{
    builder.Configuration.GetSection("Otp").Bind(options);

    if (options.CodeLength <= 0)
    {
        options.CodeLength = 4;
    }

    if (options.ResendCooldownSeconds <= 0)
    {
        options.ResendCooldownSeconds = 60;
    }

    if (options.MaxSendAttemptsPerHour <= 0)
    {
        options.MaxSendAttemptsPerHour = 5;
    }

    if (options.RegistrationExpirationMinutes <= 0)
    {
        options.RegistrationExpirationMinutes = 15;
    }

    if (options.PasswordResetExpirationMinutes <= 0)
    {
        options.PasswordResetExpirationMinutes = 10;
    }

    if (options.PasswordResetVerificationWindowMinutes <= 0)
    {
        options.PasswordResetVerificationWindowMinutes = 10;
    }
});

builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// ── Repositories ─────────────────────────────────────────────────────────────
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<IMotherProfileRepository, MotherProfileRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<IMemoryRepository, MemoryRepository>();
builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<IExerciseRepository, ExerciseRepository>();
builder.Services.AddScoped<IVaccinationRepository, VaccinationRepository>();
builder.Services.AddScoped<IGrowthRecordRepository, GrowthRecordRepository>();
builder.Services.AddScoped<IFatherProfileRepository, FatherProfileRepository>();
builder.Services.AddScoped<IChildRepository, ChildRepository>();
builder.Services.AddScoped<IUserAccountRepository, UserAccountRepository>();
builder.Services.AddScoped<IFoodRepository, FoodRepository>();
builder.Services.AddScoped<IArticleRepository, ArticleRepository>();

// ── Application Services ──────────────────────────────────────────────────────
builder.Services.AddScoped<IPostpartumSurveyService, PostpartumSurveyService>();
builder.Services.AddScoped<IPostService, PostService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IOtpService, OtpService>();
builder.Services.AddScoped<IMemoryService, MemoryService>();
builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddScoped<IExerciseService, ExerciseService>();
builder.Services.AddScoped<IVaccinationService, VaccinationService>();
builder.Services.AddScoped<IGrowthStandardsProvider, CdcGrowthStandardsProvider>();
builder.Services.AddScoped<IGrowthAnalysisEngine, GrowthAnalysisEngine>();
builder.Services.AddScoped<IGrowthTrendAnalyzer, GrowthTrendAnalyzer>();
builder.Services.AddScoped<IGrowthInsightGenerator, GrowthInsightGenerator>();
builder.Services.AddScoped<IGrowthChartDataBuilder, GrowthChartDataBuilder>();
builder.Services.AddScoped<IGrowthTrackingService, GrowthTrackingService>();
builder.Services.AddScoped<IMotherProfileService, MotherProfileService>();
builder.Services.AddScoped<IUserProfileService, UserProfileService>();
builder.Services.AddScoped<IFoodService, FoodService>();
builder.Services.AddScoped<IArticleService, ArticleService>();
builder.Services.AddScoped<IEmailService, EmailService>();

// ── Infrastructure & External Services ───────────────────────────────────────
builder.Services.AddInfrastructureServices(builder.Configuration);
// Firebase Cloud Messaging — Singleton because FirebaseApp must only be initialised once per app lifetime
builder.Services.AddSingleton<INotificationService, FcmNotificationService>();
builder.Services.AddMemoryCache();

// ── JWT Authentication ────────────────────────────────────────────────────────
// This block configures JWT authentication: validates issuer, audience, lifetime
// and signing key so that the application can authenticate users using JWT tokens.
var key = Encoding.ASCII.GetBytes(jwtSettings.Key);

var validationParameter = new TokenValidationParameters
{
    ValidateIssuer = true,
    ValidateAudience = true,
    ValidateLifetime = true,
    ValidateIssuerSigningKey = true,

    ValidIssuer = jwtSettings.Issuer,
    ValidAudience = jwtSettings.Audience,
    IssuerSigningKey = new SymmetricSecurityKey(key)
};
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = validationParameter;
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AuthorizationPolicies.AdminOnly, policy =>
        policy.RequireRole(RoleNames.Admin));
});

/******************************************************************************/

var app = builder.Build();
await ApplicationDbSeeder.SeedRolesAsync(app.Services);
await ApplicationDbSeeder.SeedAdminUserAsync(app.Services);
await ApplicationDbSeeder.SeedExercisesAsync(app.Services);
await ApplicationDbSeeder.SeedFoodsAsync(app.Services);
await ApplicationDbSeeder.SeedArticlesAsync(app.Services);


var enableSwagger = builder.Configuration.GetValue<bool?>("Swagger:Enabled") ?? true;
if (enableSwagger)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();



static JwtSettings ResolveJwtSettings(IConfiguration configuration)
{
    var settings = new JwtSettings();
    configuration.GetSection("Jwt").Bind(settings);

    settings.Key = string.IsNullOrWhiteSpace(settings.Key)
        ? "ThisIsAVerySecureSuperSecretKeyForRafiqProject123!@#"
        : settings.Key;

    settings.Issuer = string.IsNullOrWhiteSpace(settings.Issuer)
        ? "RafiqAPI"
        : settings.Issuer;

    settings.Audience = string.IsNullOrWhiteSpace(settings.Audience)
        ? "RafiqApp"
        : settings.Audience;

    if (settings.DurationInMinutes <= 0)
    {
        settings.DurationInMinutes = 60;
    }

    if (settings.RefreshTokenExpirationDays <= 0)
    {
        settings.RefreshTokenExpirationDays = 7;
    }

    return settings;
}
