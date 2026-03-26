using System.Text.Json.Serialization;

namespace Rafiq.Application.DTOs.Auth
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum OtpVerificationStatus
    {
        Verified = 1,
        InvalidCode = 2,
        Expired = 3,
        UserNotFound = 4,
        AlreadyVerified = 5,
        AccountNotEligible = 6
    }

    public class OtpVerificationResult
    {
        public bool IsSuccess { get; set; }
        public OtpVerificationStatus Status { get; set; }
        public OtpPurpose Purpose { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
