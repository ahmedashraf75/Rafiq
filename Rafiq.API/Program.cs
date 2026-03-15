using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.Services;
using Rafiq.Application.Services.Auth;
using Rafiq.Application.Services.Community;
using Rafiq.Application.Services.General;
using Rafiq.Application.Services.Medical;
using Rafiq.Application.Services.Users;
using Rafiq.Application.Settings;
using Rafiq.Application.Validators.Medical;
using Rafiq.Domain.Entities.Users;
using Rafiq.Infrastructure;
using Rafiq.Infrastructure.ExternalServices;
using Rafiq.Infrastructure.Persistence;
using Rafiq.Infrastructure.Repositories;
using Rafiq.Application.Services.Foods;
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
}
);




builder.Services.Configure<JwtSettings>(options =>
{
    options.Key = jwtSettings.Key;
    options.Issuer = jwtSettings.Issuer;
    options.Audience = jwtSettings.Audience;
    options.DurationInMinutes = jwtSettings.DurationInMinutes;
    options.RefreshTokenExpirationDays = jwtSettings.RefreshTokenExpirationDays;
});
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

    

builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<IPostpartumSurveyService, PostpartumSurveyService>();
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<IMotherProfileRepository, MotherProfileRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddScoped<IPostService, PostService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IMemoryRepository, MemoryRepository>();
builder.Services.AddScoped<IMemoryService, MemoryService>();
builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddScoped<IExerciseRepository, ExerciseRepository>();
builder.Services.AddScoped<IExerciseService, ExerciseService>();
builder.Services.AddScoped<IVaccinationRepository, VaccinationRepository>();
builder.Services.AddScoped<IVaccinationService, VaccinationService>();
builder.Services.AddScoped<IGrowthRecordRepository, GrowthRecordRepository>();
builder.Services.AddScoped<IGrowthStandardsProvider, CdcGrowthStandardsProvider>();
builder.Services.AddScoped<IGrowthAnalysisEngine, GrowthAnalysisEngine>();
builder.Services.AddScoped<IGrowthTrendAnalyzer, GrowthTrendAnalyzer>();
builder.Services.AddScoped<IGrowthInsightGenerator, GrowthInsightGenerator>();
builder.Services.AddScoped<IGrowthChartDataBuilder, GrowthChartDataBuilder>();
builder.Services.AddScoped<IGrowthTrackingService, GrowthTrackingService>();
builder.Services.AddScoped<IMotherProfileService, MotherProfileService>();
builder.Services.AddScoped<IFatherProfileRepository, FatherProfileRepository>();
builder.Services.AddScoped<IChildRepository, ChildRepository>();
// Firebase Cloud Messaging — Singleton because FirebaseApp must only be initialised once per app lifetime
builder.Services.AddSingleton<INotificationService, FcmNotificationService>();
builder.Services.AddScoped<IFoodRepository, FoodRepository>();
builder.Services.AddScoped<IFoodService, FoodService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddMemoryCache();
// JWT Authentication Configuration
/************************************************************************************************/
//this block of code is responsible for configuring JWT authentication in the application.
//It retrieves JWT settings from the configuration, sets up token validation parameters,
//and adds JWT bearer authentication to the service collection.
// in simple terms, it ensures that the application can authenticate users using JWT tokens by
// validating the token's issuer, audience, lifetime, and signing key based on the provided settings.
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

/************************************************************************************************/

var app = builder.Build();
await ApplicationDbSeeder.InitializeAsync(app.Services);


using (var scope = app.Services.CreateScope())
{
    var body = @"
<html>
<body style='font-family:Arial; background-color:#f4f4f4; padding:20px;'>
    <div style='background:#ffffff; padding:25px; border-radius:10px; text-align:center;'>
        <h2 style='color:#333333; font-size:26px; font-weight:bold;'>
            وصلتو لفين في الاسكريبت؟
        </h2>

        <p style='font-size:20px; font-weight:bold; color:#d9534f;'>
            ضروري تكونوا حافظين و واثقين
        </p>

        <p style='font-size:16px; color:#555;'>
            لو في أي مشكلة بلغوني فوراً.
            البروفه بكره قبل الفطار وكمان هنعمل واحده او اتنين بعده لحد مانزهق
        </p>
    </div>
</body>
</html>
";
    var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
    for(int i = 0; i < 8; i++)
    {
        List<string> Emails = new List<string>
        {
            "7azemibrahim@gmail.com",
            "ahmeedreeda11@gmail.com",
            "myrnanader4@gmail.com",
            "ahmed9924as@gmail.com",
            "mohamedayman5576@gmail.com",
            "hatmbdalnby535@gmail.com",
            "Ahmedbahgat223@gmail.com",
            "ehabm7886@gmail.com",
            "mennamohammed.6102@gmail.com"
        };
        await emailService.SendEmailAsync(Emails[i],"The best team in college, remember the first meeting?",body);
    }
    
}





// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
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
