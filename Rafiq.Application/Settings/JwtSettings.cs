using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Application.Settings
{
    public class JwtSettings
    {
        public string Key { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public double DurationInMinutes { get; set; }
        public double RefreshTokenExpirationDays { get; set; }
    }
}
