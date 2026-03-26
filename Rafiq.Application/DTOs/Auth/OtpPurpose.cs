using System.Text.Json.Serialization;

namespace Rafiq.Application.DTOs.Auth
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum OtpPurpose
    {
        Registration = 1,
        PasswordReset = 2
    }
}
