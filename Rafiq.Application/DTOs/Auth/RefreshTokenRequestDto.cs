using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Application.DTOs.Auth
{
    public class RefreshTokenRequestDto
    {
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}
