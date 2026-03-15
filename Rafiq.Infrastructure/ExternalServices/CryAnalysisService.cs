using Microsoft.Extensions.Logging;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Domain.Enums;
using System.IO;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Rafiq.Infrastructure.ExternalServices
{
    public class CryAnalysisService : ICryAnalysisService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CryAnalysisService> _logger;

        public CryAnalysisService(HttpClient httpClient, ILogger<CryAnalysisService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<string> AnalyzeAudioAsync(
            Stream audioStream,
            string fileName,
            string? contentType,
            CancellationToken cancellationToken = default)
        {
            if (audioStream == null || !audioStream.CanRead)
            {
                return "Unknown";
            }

            if (audioStream.CanSeek)
            {
                audioStream.Position = 0;
            }

            try
            {
                using var form = new MultipartFormDataContent();
                using var streamContent = new StreamContent(audioStream);

                streamContent.Headers.ContentType = new MediaTypeHeaderValue(
                    string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType);

                var safeFileName = string.IsNullOrWhiteSpace(fileName) ? "audio.wav" : fileName;
                form.Add(streamContent, "file", safeFileName);

                using var response = await _httpClient.PostAsync("/analyze", form, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Cry analysis API returned non-success status code: {StatusCode}", response.StatusCode);
                    return "UnKnown";
                }

                await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);

                var apiResponse = await JsonSerializer.DeserializeAsync<AiFriendResponse>(
                    responseStream,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true },
                    cancellationToken);

                var label = apiResponse?.Label?.Trim().ToLowerInvariant();

                if (string.IsNullOrWhiteSpace(label))
                {
                    _logger.LogWarning("Cry analysis API returned empty or whitespace label.");
                    return "UnKnown";
                }
                return label;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to analyze cry audio stream.");
                return "UnKnown";
            }
        }

     
        private sealed class AiFriendResponse
        {
            public string? Label { get; set; }
            public double Score { get; set; }
        }
    }
}
