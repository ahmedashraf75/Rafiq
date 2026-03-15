using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Infrastructure.ExternalServices;
using Rafiq.Infrastructure.FileStorage;
using System;

namespace Rafiq.Infrastructure
{
    public static class DependencyInjection
    {
        //this method is an extension method to IServiceCollection
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // File storage
            services.AddScoped<IFileStorageService, LocalFileService>();

            // Cry analysis (external HTTP service)
            var cryAnalysisBaseUrl = configuration["ExternalServices:CryAnalysis:BaseUrl"] ?? "https://mohamedEhab.com";

            services.AddHttpClient<ICryAnalysisService, CryAnalysisService>(client =>
            {
                client.BaseAddress = new Uri(cryAnalysisBaseUrl);
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            // Delivery prediction (external HTTP service)
            var deliveryPredictionBaseUrl = configuration["ExternalServices:DeliveryPrediction:BaseUrl"] ?? "https://localhost";

            services.AddHttpClient<IDeliveryPredictionService, DeliveryPredictionService>(client =>
            {
                client.BaseAddress = new Uri(deliveryPredictionBaseUrl);
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            return services;
        }
    }
}

