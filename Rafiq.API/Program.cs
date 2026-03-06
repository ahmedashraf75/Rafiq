using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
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
//builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);
builder.Services.AddScoped<IPostpartumSurveyService, PostpartumSurveyService>();
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddScoped<IPostService, PostService>();
builder.Services.AddScoped<IApplicationDbContext>(provider =>provider.GetRequiredService<ApplicationDbContext>());
builder.Services.AddScoped<IArticleService, ArticleService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
