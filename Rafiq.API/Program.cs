using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rafiq.Domain.Entities.Users;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.Services;
using Rafiq.Application.Services.Community;
using Rafiq.Application.Validators.Medical;
using Rafiq.Infrastructure;
using Rafiq.Infrastructure.Persistence;
using Rafiq.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<
    SubmitPostpartumSurveyDtoValidator>();
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<IPostpartumSurveyService, PostpartumSurveyService>();
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddScoped<IPostService, PostService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
