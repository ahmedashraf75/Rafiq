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
            //relativeFilePath is something like "uploads/Ahmed.wav"
            var fullPath = Path.Combine(_env.ContentRootPath, relativeFilePath);

            if (!File.Exists(fullPath))
                return new CryAnalysisResult { Reason = CryReason.Unknown, Confidence = 0 };
            try
            {
                using var form = new MultipartFormDataContent();
                //I pick up the baby's actual audio file from the MomCare server's hard drive.
                //The fileStream does this physical lifting.
                using var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
                //The streamContent acts as this bag so the file can travel safely.
                using var streamContent = new StreamContent(fileStream);


                //I tell the AI server that my file is a sound recording.
                streamContent.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");
                form.Add(streamContent, "file" ,"audio.wav");

                var response = await _httpClient.PostAsync("/analyze", form);

                if (!response.IsSuccessStatusCode)
                {
                    return new CryAnalysisResult { Reason = CryReason.Unknown, Confidence = 0 };
                }

                var json = await response.Content.ReadAsStringAsync();

                var apiResponse = JsonSerializer.Deserialize<AiFriendResponse>
                    (json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });


                switch(apiResponse?.Label)
                {
                    case "hungry":
                        return new CryAnalysisResult { Reason = CryReason.Hungry, Confidence = apiResponse.Score };
                    case "tired":
                        return new CryAnalysisResult { Reason = CryReason.Tired, Confidence = apiResponse.Score };
                    case "sleep":
                        return new CryAnalysisResult { Reason = CryReason.Sleep, Confidence = apiResponse.Score };
                    default:
                        return new CryAnalysisResult { Reason = CryReason.Unknown, Confidence = 0 };
                }

               
            }
            catch (Exception)
            {
                return new CryAnalysisResult { Reason = CryReason.Unknown, Confidence = 100 };
            }

        }
        private class AiFriendResponse
        {
            public string? Label { get; set; }
            public double Score { get; set; }
        }
    }
}
