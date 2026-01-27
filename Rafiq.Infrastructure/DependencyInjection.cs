using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.Services;
using Rafiq.Infrastructure.ExternalServices;
using Rafiq.Infrastructure.FileStorage;
using Rafiq.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Infrastructure
{
    public static class DependencyInjection
    {
        //this method is an extension method to IServiceCollection
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            //AddScoped: This means "Create a new one for each HTTP request."
            services.AddScoped<IFileStorageService, LocalFileService>();
            services.AddHttpClient<ICryAnalysisService, CryAnalysisService>(client =>
            {
                client.BaseAddress = new Uri("https://mohamedEhab.com");
                client.Timeout = TimeSpan.FromSeconds(30);
            });
            
            // Register Survey services
            services.AddScoped<ISurveyService, SurveyService>();
            services.AddScoped<ISurveyRepository, SurveyRepository>();
            
            return services;
        }
    }
}
