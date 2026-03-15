using Rafiq.Domain.Enums;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface ICryAnalysisService
    {
        Task<string> AnalyzeAudioAsync(
            Stream audioStream,
            string fileName,
            string? contentType,
            CancellationToken cancellationToken = default);
    }

    public class CryAnalysisResult
    {
        public CryReason Reason { get; set; }
        public double Confidence { get; set; }
    }
}
