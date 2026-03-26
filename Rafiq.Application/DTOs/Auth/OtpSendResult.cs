using System;
using System.Text.Json.Serialization;

namespace Rafiq.Application.DTOs.Auth
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum OtpSendStatus
    {
        Sent = 1,
        InvalidRequest = 2,
        CooldownActive = 3,
        TooManyRequests = 4,
        UserNotFound = 5,
        AlreadyVerified = 6,
        AccountNotEligible = 7,
        DeliveryUnavailable = 8
    }

    public class OtpSendResult
    {
        public bool IsSuccess { get; set; }
        public OtpSendStatus Status { get; set; }
        public OtpPurpose Purpose { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? RetryAfterSeconds { get; set; }
        public DateTime? ExpiresAtUtc { get; set; }
    }
}
