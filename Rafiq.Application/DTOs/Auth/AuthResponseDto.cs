using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Application.DTOs.Auth
{
    public class AuthResponseDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;         // The short-lived JWT
        public string RefreshToken { get; set; } = string.Empty;  // The long-lived Refresh Token
    }
}
