using Rafiq.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResultDto> RegisterAsync(RegisterDto request);
        Task<AuthResultDto> LoginAsync(LoginDto request);
        Task<AuthResultDto> RefreshTokenAsync(RefreshTokenRequestDto request);
    }
}
