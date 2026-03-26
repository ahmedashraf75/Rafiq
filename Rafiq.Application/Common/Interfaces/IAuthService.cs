using Rafiq.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
        Task<AuthResponseDto> RefreshTokenAsync(TokenRequestDto request);
        Task<AuthResponseDto> ChangePasswordAsync(Guid userId, ChangePasswordDto request);
        Task<OtpSendResult> ForgetPasswordAsync(ForgetPasswordDto request);
        Task<OtpVerificationResult> VerifyOtpAsync(VerifyOtpDto request);
        Task<OtpSendResult> ResendOtpAsync(ResendOtpRequestDto request);
        Task<bool> ResetPasswordAsync(ResetPasswordDto request);
        Task<bool> LogoutAsync(Guid userId);
        Task<AuthResponseDto> VerifyRegistrationOtpAsync(VerifyRegistrationOtpDto request);
        Task<AuthResponseDto> MakeAdminAsync(MakeAdminRequestDto request);
    }
}
