using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Application.Common.Interfaces
{
    public interface ICryAnalysisService
    {
        Task<CryAnalysisResult> AnalyzeAudioAsync(string filePath);
    }
    public class CryAnalysisResult
    {
        public CryReason Reason { get; set; }
        public double Confidence { get; set; }
    }
}
