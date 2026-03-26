using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Rafiq.Application.Common.Authorization;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Auth;
using Rafiq.Application.Settings;
using Rafiq.Domain.Entities.Users;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Rafiq.Application.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly JwtSettings _jwtSettings;
        private readonly IMotherProfileRepository _motherProfileRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IFatherProfileRepository _fatherProfileRepository;
        private readonly IOtpService _otpService;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole<Guid>> roleManager,
            IOptions<JwtSettings> jwtOptions,
            IMotherProfileRepository motherProfileRepository,
            IRefreshTokenRepository refreshTokenRepository,
            IFatherProfileRepository fatherProfileRepository,
            IOtpService otpService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jwtSettings = jwtOptions.Value;
            _motherProfileRepository = motherProfileRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _fatherProfileRepository = fatherProfileRepository;
            _otpService = otpService;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            if (!TryResolveProfileType(request, out var profileType, out var normalizedRole))
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Invalid profile type. Allowed values are MotherProfile or FatherProfile."
                };
            }

            if (!await _roleManager.RoleExistsAsync(normalizedRole))
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = $"Role '{normalizedRole}' is not configured. Please contact support."
                };
            }

            var userExists = await _userManager.FindByEmailAsync(request.Email);
            if (userExists != null)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "User already exists"
                };
            }

            var nameParts = request.FullName.Split(' ', 2);
            var firstName = nameParts.Length > 0 ? nameParts[0] : string.Empty;
            var lastName = nameParts.Length > 1 ? nameParts[1] : string.Empty;

            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FirstName = firstName,
                LastName = lastName,
                DateOfBirth = request.DateOfBirth,
                IsActive = false,
                IsEmailVerified = false,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(error => error.Description));
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = $"User creation failed: {errors}"
                };
            }

            var addRoleResult = await _userManager.AddToRoleAsync(user, normalizedRole);
            if (!addRoleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                var roleErrors = string.Join(", ", addRoleResult.Errors.Select(error => error.Description));
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = $"Failed to assign role: {roleErrors}"
                };
            }

            try
            {
                if (profileType == RoleNames.MotherProfile)
                {
                    var profile = new MotherProfile
                    {
                        UserId = user.Id,
                        IsPregnant = request.CurrentPregnancyWeek.HasValue
                    };

                    if (request.CurrentPregnancyWeek.HasValue)
                    {
                        var weeksRemaining = 40 - request.CurrentPregnancyWeek.Value;
                        profile.PregnancyDueDate = DateTime.UtcNow.AddDays(weeksRemaining * 7);
                    }

                    await _motherProfileRepository.CreateAsync(profile);
                }
                else if (profileType == RoleNames.FatherProfile)
                {
                    await _fatherProfileRepository.CreateAsync(new FatherProfile
                    {
                        UserId = user.Id
                    });
                }
            }
            catch
            {
                await _userManager.DeleteAsync(user);
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Failed to create profile for this account."
                };
            }

            var otpResult = await _otpService.StartOtpChallengeAsync(user, OtpPurpose.Registration);

            return new AuthResponseDto
            {
                IsSuccess = true,
                Message = otpResult.IsSuccess
                    ? "User registered successfully. An OTP has been sent to your email."
                    : "User registered successfully, but OTP delivery is not available right now. Please use the resend OTP endpoint.",
                Token = string.Empty,
                RefreshToken = string.Empty
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser == null)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Invalid email or password"
                };
            }

            if (!existingUser.IsActive || !existingUser.IsEmailVerified)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Please verify your email before logging in. Use the resend OTP endpoint if you need a new code."
                };
            }

            var isPasswordValid = await _userManager.CheckPasswordAsync(existingUser, request.Password);
            if (!isPasswordValid)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Invalid email or password"
                };
            }

            var userRoles = await _userManager.GetRolesAsync(existingUser);
            var token = GenerateJwtToken(existingUser, userRoles);
            var refreshTokenString = GenerateRefreshToken();

            var refreshToken = new RefreshToken
            {
                Token = refreshTokenString,
                ExpiresOn = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
                ApplicationUserId = existingUser.Id
            };

            await _refreshTokenRepository.AddAsync(refreshToken);

            return new AuthResponseDto
            {
                IsSuccess = true,
                Message = "Login successful",
                Token = token,
                RefreshToken = refreshTokenString
            };
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(TokenRequestDto request)
        {
            var principal = GetPrincipalFromExpiredToken(request.AccessToken);
            if (principal == null)
            {
                return new AuthResponseDto { IsSuccess = false, Message = "Invalid access token" };
            }

            var claims = principal.Claims.ToList();
            var userIdClaim = claims.FirstOrDefault(claim => claim.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return new AuthResponseDto { IsSuccess = false, Message = "Invalid access token" };
            }

            var userId = Guid.Parse(userIdClaim.Value);
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return new AuthResponseDto { IsSuccess = false, Message = "User not found" };
            }

            var existingToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken);
            if (existingToken == null || existingToken.ApplicationUserId != user.Id)
            {
                return new AuthResponseDto { IsSuccess = false, Message = "Invalid refresh token" };
            }

            if (existingToken.IsExpired)
            {
                return new AuthResponseDto { IsSuccess = false, Message = "Refresh token has expired please log-in again" };
            }

            if (!existingToken.IsActive)
            {
                return new AuthResponseDto { IsSuccess = false, Message = "Refresh token was revoked" };
            }

            existingToken.RevokedOn = DateTime.UtcNow;
            await _refreshTokenRepository.UpdateAsync(existingToken);

            var userRoles = await _userManager.GetRolesAsync(user);
            var newJwtToken = GenerateJwtToken(user, userRoles);
            var newRefreshTokenString = GenerateRefreshToken();

            var newRefreshToken = new RefreshToken
            {
                Token = newRefreshTokenString,
                ExpiresOn = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
                ApplicationUserId = user.Id
            };

            await _refreshTokenRepository.AddAsync(newRefreshToken);

            return new AuthResponseDto
            {
                IsSuccess = true,
                Message = "Token refreshed successfully",
                Token = newJwtToken,
                RefreshToken = newRefreshTokenString
            };
        }

        public async Task<AuthResponseDto> VerifyRegistrationOtpAsync(VerifyRegistrationOtpDto request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                return new AuthResponseDto { IsSuccess = false, Message = "User not found." };
            }

            if (user.IsEmailVerified)
            {
                return new AuthResponseDto { IsSuccess = false, Message = "Email is already verified. You can log in." };
            }

            var verificationResult = await _otpService.VerifyOtpAsync(request.Email, request.OtpCode, OtpPurpose.Registration);
            if (!verificationResult.IsSuccess)
            {
                return new AuthResponseDto { IsSuccess = false, Message = verificationResult.Message };
            }

            user.IsEmailVerified = true;
            user.IsActive = true;
            await _userManager.UpdateAsync(user);

            var userRoles = await _userManager.GetRolesAsync(user);
            var token = GenerateJwtToken(user, userRoles);
            var refreshTokenString = GenerateRefreshToken();

            var refreshToken = new RefreshToken
            {
                Token = refreshTokenString,
                ExpiresOn = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
                ApplicationUserId = user.Id
            };

            await _refreshTokenRepository.AddAsync(refreshToken);

            return new AuthResponseDto
            {
                IsSuccess = true,
                Message = "Email verified successfully.",
                Token = token,
                RefreshToken = refreshTokenString
            };
        }

        public async Task<AuthResponseDto> ChangePasswordAsync(Guid userId, ChangePasswordDto request)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return new AuthResponseDto { IsSuccess = false, Message = "User not found" };
            }

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = string.Join(", ", result.Errors.Select(error => error.Description))
                };
            }

            return new AuthResponseDto { IsSuccess = true, Message = "Password changed successfully." };
        }

        public async Task<OtpSendResult> ForgetPasswordAsync(ForgetPasswordDto request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                return new OtpSendResult
                {
                    IsSuccess = false,
                    Status = OtpSendStatus.UserNotFound,
                    Purpose = OtpPurpose.PasswordReset,
                    Message = "No account was found for the provided email."
                };
            }

            return await _otpService.StartOtpChallengeAsync(user, OtpPurpose.PasswordReset);
        }

        public async Task<OtpVerificationResult> VerifyOtpAsync(VerifyOtpDto request)
        {
            return await _otpService.VerifyOtpAsync(request.Email, request.OtpCode, OtpPurpose.PasswordReset);
        }

        public async Task<OtpSendResult> ResendOtpAsync(ResendOtpRequestDto request)
        {
            if (request.Purpose is null)
            {
                return new OtpSendResult
                {
                    IsSuccess = false,
                    Status = OtpSendStatus.InvalidRequest,
                    Purpose = OtpPurpose.Registration,
                    Message = "OTP purpose is required."
                };
            }

            return await _otpService.ResendOtpAsync(request.Identifier, request.Purpose.Value);
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordDto request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                return false;
            }

            if (!_otpService.IsPasswordResetVerified(user))
            {
                return false;
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, request.NewPassword);
            if (!result.Succeeded)
            {
                return false;
            }

            _otpService.ClearPasswordResetVerification(user);
            return true;
        }

        public async Task<bool> LogoutAsync(Guid userId)
        {
            var tokens = await _refreshTokenRepository.GetAllTokensByUserIdAsync(userId);
            var userTokens = tokens.Where(token => token.IsActive).ToList();

            foreach (var token in userTokens)
            {
                token.RevokedOn = DateTime.UtcNow;
                await _refreshTokenRepository.UpdateAsync(token);
            }

            return true;
        }

        public async Task<AuthResponseDto> MakeAdminAsync(MakeAdminRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Target email is required."
                };
            }

            if (!await _roleManager.RoleExistsAsync(RoleNames.Admin))
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Admin role is not configured."
                };
            }

            var user = await _userManager.FindByEmailAsync(request.Email.Trim());
            if (user == null)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "User not found."
                };
            }

            if (await _userManager.IsInRoleAsync(user, RoleNames.Admin))
            {
                return new AuthResponseDto
                {
                    IsSuccess = true,
                    Message = "User is already an admin."
                };
            }

            var addResult = await _userManager.AddToRoleAsync(user, RoleNames.Admin);
            if (!addResult.Succeeded)
            {
                var errors = string.Join(", ", addResult.Errors.Select(error => error.Description));
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = $"Failed to assign Admin role: {errors}"
                };
            }

            return new AuthResponseDto
            {
                IsSuccess = true,
                Message = "Admin role assigned successfully."
            };
        }

        private string GenerateJwtToken(ApplicationUser user, IEnumerable<string> roles)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var role in roles.Where(role => !string.IsNullOrWhiteSpace(role)).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.DurationInMinutes),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static bool TryResolveProfileType(RegisterRequestDto request, out string profileType, out string roleName)
        {
            var rawValue = string.IsNullOrWhiteSpace(request.ProfileType) ? request.Role : request.ProfileType;
            var normalized = rawValue?.Replace(" ", string.Empty, StringComparison.OrdinalIgnoreCase).Trim();

            if (string.Equals(normalized, RoleNames.MotherProfile, StringComparison.OrdinalIgnoreCase))
            {
                profileType = RoleNames.MotherProfile;
                roleName = RoleNames.MotherProfile;
                return true;
            }

            if (string.Equals(normalized, RoleNames.FatherProfile, StringComparison.OrdinalIgnoreCase))
            {
                profileType = RoleNames.FatherProfile;
                roleName = RoleNames.FatherProfile;
                return true;
            }

            profileType = string.Empty;
            roleName = string.Empty;
            return false;
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = true,
                ValidateIssuer = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key)),
                ValidateLifetime = false,
                ValidIssuer = _jwtSettings.Issuer,
                ValidAudience = _jwtSettings.Audience
            };

            try
            {
                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken validatedToken);
                var jwtToken = validatedToken as JwtSecurityToken;
                var expectedAlgorithm = SecurityAlgorithms.HmacSha256;
                if (jwtToken == null || !jwtToken.Header.Alg.Equals(expectedAlgorithm, StringComparison.InvariantCultureIgnoreCase))
                {
                    return null;
                }

                return principal;
            }
            catch (SecurityTokenException)
            {
                return null;
            }
            catch (ArgumentException)
            {
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
