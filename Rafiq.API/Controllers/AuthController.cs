using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Authorization;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Auth;
using System.Security.Claims;

namespace Rafiq.API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            // The password confirmation check ideally happens on the Mobile App, 
            // but you can double check it here using FluentValidation if you want.
            var result = await _authService.RegisterAsync(request);
            if (!result.IsSuccess)
            {
                // Return 400 Bad Request with the error message
                return BadRequest(result);
            }
            // Return 200 OK with the Token
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var result = await _authService.LoginAsync(request);
            if (!result.IsSuccess)
            {
                return Unauthorized(result);
            }
            return Ok(result);
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] TokenRequestDto request)
        {
            var result = await _authService.RefreshTokenAsync(request);
            if (!result.IsSuccess)
            {
                return Unauthorized(result);
            }
            return Ok(result);
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto request)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

            var result = await _authService.ChangePasswordAsync(userId, request);
            if (!result.IsSuccess) return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("forget-password")]
        public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordDto request)
        {
            var success = await _authService.ForgetPasswordAsync(request);
            if (!success) return BadRequest(new { status = "Error", message = "Could not process your request." });

            return Ok(new { status = "Success", message = "OTP sent to your email." });
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto request)
        {
            var success = await _authService.VerifyOtpAsync(request);
            if (!success) return BadRequest(new { status = "Error", message = "Invalid OTP or Email." });

            return Ok(new { status = "Success", message = "OTP verified successfully." });
        }

        [HttpPost("verify-registration")]
        public async Task<IActionResult> VerifyRegistration([FromBody] VerifyRegistrationOtpDto request)
        {
            var result = await _authService.VerifyRegistrationOtpAsync(request);
            if (!result.IsSuccess)
            {
                // Return 400 Bad Request if OTP is invalid
                return BadRequest(result);
            }
            // Return 200 OK with the Token
            return Ok(result);
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto request)
        {
            var success = await _authService.ResetPasswordAsync(request);
            if (!success) return BadRequest(new { status = "Error", message = "Could not reset password. Ensure OTP was verified." });

            return Ok(new { status = "Success", message = "Password reset successfully." });
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

            await _authService.LogoutAsync(userId);
            return Ok(new { status = "Success", message = "Logged out successfully." });
        }

        [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
        [HttpPost("make-admin")]
        public async Task<IActionResult> MakeAdmin([FromBody] MakeAdminRequestDto request)
        {
            var result = await _authService.MakeAdminAsync(request);
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
