using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Rafiq.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Rafiq.Infrastructure.ExternalServices
{
    public class DeliveryPredictionService : IDeliveryPredictionService
    {
        private static readonly HashSet<string> AllowedPredictions = new(StringComparer.OrdinalIgnoreCase)
        {
            "csection",
            "normal"
        };

        private readonly HttpClient _httpClient;
        private readonly ILogger<DeliveryPredictionService> _logger;
        private readonly string _predictPath;

        public DeliveryPredictionService(
            HttpClient httpClient,
            ILogger<DeliveryPredictionService> logger,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _predictPath = configuration["ExternalServices:DeliveryPrediction:PredictPath"] ?? "/predict";
        }

        public async Task<string> PredictAsync(IReadOnlyList<double> features, CancellationToken cancellationToken = default)
        {
            if (features == null || features.Count == 0)
            {
                throw new ArgumentException("Features array cannot be null or empty.", nameof(features));
            }

            using var content = JsonContent.Create(features);
            using var response = await _httpClient.PostAsync(_predictPath, content, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Delivery prediction API returned {(int)response.StatusCode}. Body: {responseBody}");
            }

            var prediction = ExtractPrediction(responseBody);
            if (string.IsNullOrWhiteSpace(prediction))
            {
                throw new InvalidOperationException("Delivery prediction API returned an empty prediction.");
            }

            if (!AllowedPredictions.Contains(prediction))
            {
                _logger.LogWarning("Unexpected delivery prediction value returned by AI service: {Prediction}", prediction);
            }

            return prediction;
        }

        private static string? ExtractPrediction(string rawResponse)
        {
            if (string.IsNullOrWhiteSpace(rawResponse))
            {
                return null;
            }

            var trimmed = rawResponse.Trim();

            if (trimmed.StartsWith("{", StringComparison.Ordinal))
            {
                using var doc = JsonDocument.Parse(trimmed);
                var root = doc.RootElement;

                if (TryGetString(root, "prediction", out var prediction) ||
                    TryGetString(root, "result", out prediction) ||
                    TryGetString(root, "label", out prediction) ||
                    TryGetString(root, "deliveryType", out prediction) ||
                    TryGetString(root, "delivery_type", out prediction))
                {
                    return Normalize(prediction);
                }
            }

            if (trimmed.StartsWith("[", StringComparison.Ordinal))
            {
                using var doc = JsonDocument.Parse(trimmed);
                var root = doc.RootElement;

                if (root.ValueKind == JsonValueKind.Array &&
                    root.GetArrayLength() > 0 &&
                    root[0].ValueKind == JsonValueKind.String)
                {
                    return Normalize(root[0].GetString());
                }
            }

            return Normalize(trimmed.Trim('"'));
        }

        private static bool TryGetString(JsonElement root, string propertyName, out string? value)
        {
            value = null;
            if (!root.TryGetProperty(propertyName, out var property) || property.ValueKind != JsonValueKind.String)
            {
                return false;
            }

            value = property.GetString();
            return !string.IsNullOrWhiteSpace(value);
        }

        private static string? Normalize(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return value.Trim().Trim('"').ToLowerInvariant();
        }
    }
}
