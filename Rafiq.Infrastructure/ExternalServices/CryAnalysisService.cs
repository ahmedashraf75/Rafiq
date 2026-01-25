using Microsoft.AspNetCore.Hosting;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Rafiq.Infrastructure.ExternalServices
{
    public class CryAnalysisService : ICryAnalysisService
    {
        private readonly HttpClient _httpClient;
        private readonly IWebHostEnvironment _env;

        public CryAnalysisService(HttpClient httpClient, IWebHostEnvironment env)
        {
            _httpClient = httpClient;
            _env = env;
        }
        public async Task<CryAnalysisResult> AnalyzeAudioAsync(string relativeFilePath)
        {
            var fullPath = Path.Combine(_env.WebRootPath, relativeFilePath);

            if (!File.Exists(fullPath))
                return new CryAnalysisResult { Reason = CryReason.Unknown, Confidence = 0 };
            try
            {
                using var form = new MultipartFormDataContent();
                //You are opening a file and wrapping it
                //so it can be sent over HTTP (for example: returned from an API).
                using var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
                using var streamContent = new StreamContent(fileStream);
                //Tell the browser / client: "The file I am sending you is a WAV audio file"
                streamContent.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");
                form.Add(streamContent, "file","audio.wav");

                var response = await _httpClient.PostAsync("/analyze", form);

                if (!response.IsSuccessStatusCode)
                {
                    return new CryAnalysisResult { Reason = CryReason.Unknown, Confidence = 0 };
                }
                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<AiFriendResponse>(json,
                     new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return new CryAnalysisResult
                {
                    Reason = apiResponse?.Label switch
                    {
                        "hungry" => CryReason.Hungry,
                        "tired" => CryReason.Tired,
                        "sleep" => CryReason.Sleep,
                        _ => CryReason.Unknown
                    },
                    Confidence = apiResponse?.Score ?? 0
                };
            }
            catch (Exception)
            {
                return new CryAnalysisResult { Reason = CryReason.Unknown, Confidence = 0 };
            }

        }
        private class AiFriendResponse
        {
            public string? Label { get; set; }
            public double Score { get; set; }
        }
    }
}
