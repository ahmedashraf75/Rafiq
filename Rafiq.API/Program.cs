using System.Reflection;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Rafiq.API.Middleware;
using Rafiq.Application.Validators;
using Rafiq.Infrastructure;
using Rafiq.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// ===== Logging Configuration =====
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Information);

// Filter EF Core logs to Warning level only
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);
// Keep Rafiq application logs at Information level
builder.Logging.AddFilter("Rafiq", LogLevel.Information);

// ===== Services =====
builder.Services.AddControllers();

// FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<SubmitSurveyRequestDtoValidator>();

// Swagger/OpenAPI Configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Rafiq Platform API",
        Version = "v1",
        Description = "Back-end services for Rafiq."
    });

    // Enable XML comments for detailed documentation
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});


// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Infrastructure services (includes Survey services)
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

// ===== Middleware Pipeline =====
// Swagger UI (Development only)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Rafiq API v1");
        options.RoutePrefix = string.Empty;
        options.DocumentTitle = "Rafiq API Documentation";
    });
}


app.UseHttpsRedirection();

// Global exception handling (must be early in pipeline)
app.UseMiddleware<CustomExceptionMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();

