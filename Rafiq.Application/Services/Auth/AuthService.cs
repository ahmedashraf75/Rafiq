using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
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
using Microsoft.Extensions.Caching.Memory;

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
        private readonly IMemoryCache _memoryCache;
        private readonly IEmailService _emailService;

        public AuthService(UserManager<ApplicationUser> userManager,
                            RoleManager<IdentityRole<Guid>> roleManager,
                                IConfiguration configuration,
                               IOptions<JwtSettings> jwtOptions,
                               IMotherProfileRepository motherProfileRepository,
                               IRefreshTokenRepository refreshTokenRepository,
                               IFatherProfileRepository fatherProfileRepository,
                               IMemoryCache memoryCache,
                               IEmailService emailService)
        {

            _userManager = userManager;
            _roleManager = roleManager;
            _jwtSettings = jwtOptions.Value;
            _motherProfileRepository = motherProfileRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _fatherProfileRepository = fatherProfileRepository;
            _memoryCache = memoryCache;
            _emailService = emailService;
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
                IsActive = false, // User is inactive until email is verified
                IsEmailVerified = false,
                CreatedAt = DateTime.UtcNow
            };
            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new AuthResponseDto { IsSuccess = false, Message = $"User creation failed: {errors}" };
            }

            // 1. Assign role based on validated profile type (no dynamic role creation).
            var addRoleResult = await _userManager.AddToRoleAsync(user, normalizedRole);
            if (!addRoleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                var roleErrors = string.Join(", ", addRoleResult.Errors.Select(e => e.Description));
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = $"Failed to assign role: {roleErrors}"
                };
            }

            // 2. Create MotherProfile or FatherProfile if role matches
            try
            {
                if (profileType == RoleNames.MotherProfile)
                {
                    var profile = new MotherProfile
                    {
                        UserId = user.Id,
                        IsPregnant = request.CurrentPregnancyWeek.HasValue
                    };

                    // If she is pregnant, calculate the due date
                    if (request.CurrentPregnancyWeek.HasValue)
                    {
                        int weeksRemaining = 40 - request.CurrentPregnancyWeek.Value;
                        profile.PregnancyDueDate = DateTime.UtcNow.AddDays(weeksRemaining * 7);
                    }

                    await _motherProfileRepository.CreateAsync(profile);
                }
                else if (profileType == RoleNames.FatherProfile)
                {
                    var profile = new FatherProfile
                    {
                        UserId = user.Id
                    };

                    await _fatherProfileRepository.CreateAsync(profile);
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

            // 3. Generate and Send OTP instead of returning JWT tokens
            var otp = new Random().Next(1000, 9999).ToString();
            
            // Store in memory cache for 15 minutes (using a specific prefix for registration)
            _memoryCache.Set($"REG_OTP_{request.Email}", otp, TimeSpan.FromMinutes(15));
            
            // Send OTP via Email
            await _emailService.SendEmailAsync(
                request.Email, 
                "Verify Your Email - Rafiq", 
                $"Welcome to Rafiq! Your email verification code is: {otp}. It is valid for 15 minutes."
            );
            

            // Return success without JWT tokens. The mobile app must transition to the OTP screen.
            return new AuthResponseDto
            {
                IsSuccess = true,
                Message = "User registered successfully. An OTP has been sent to your email.",
                Token = string.Empty,
                RefreshToken = string.Empty
            };
        }



        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            // Check if the user exists
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser == null)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Invalid email or password"
                };
            }

            // Guard against unverified users logging in
            if (!existingUser.IsActive || !existingUser.IsEmailVerified)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Please verify your email before logging in. If you need a new OTP, try registering again."
                };
            }

            // Check if the password is correct
            var isPasswordValid = await _userManager.CheckPasswordAsync(existingUser, request.Password);
            if (!isPasswordValid)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Invalid email or password"
                };
            }
            // Generate JWT token
            var userRoles = await _userManager.GetRolesAsync(existingUser);
            // Generate JWT token and refresh token
            var token = GenerateJwtToken(existingUser, userRoles);
            var refreshTokenString = GenerateRefreshToken();

            var refreshToken = new RefreshToken
            {
                Token = refreshTokenString,
                ExpiresOn = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
                ApplicationUserId = existingUser.Id
            };

            // Save refresh token using the repository
            await _refreshTokenRepository.AddAsync(refreshToken);

            return new AuthResponseDto
            {
                IsSuccess = true,
                Message = "Login successful",
                Token = token,
                RefreshToken = refreshTokenString
            };

        }

        // This method will validate the refresh token,
        // generate a new JWT token and a new refresh token,
        // and update the database with the new refresh token and its expiry time.
        public async Task<AuthResponseDto> RefreshTokenAsync(TokenRequestDto request)
        {
            var principal = GetPrincipalFromExpiredToken(request.AccessToken);
            if (principal == null)
            {
                return new AuthResponseDto { IsSuccess = false, Message = "Invalid access token" };
            }
            var Claims = principal.Claims.ToList();
            var userIdClaim = Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return new AuthResponseDto { IsSuccess = false, Message = "Invalid access token" };
            }
            var userId = Guid.Parse(userIdClaim.Value);
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) {
                return new AuthResponseDto { IsSuccess = false, Message = "User not found" };
            }

            // Find the specific refresh token in the database
            var existingToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken);

            if(existingToken == null || existingToken.ApplicationUserId != user.Id)
            {
                return new AuthResponseDto { IsSuccess = false, Message = "Invalid refresh token" };
            }
            if(existingToken.IsExpired)
            {
                return new AuthResponseDto { IsSuccess = false, Message = "Refresh token has expired please log-in again" };
            }
            if(!existingToken.IsActive)
            {
                return new AuthResponseDto { IsSuccess = false, Message = "Refresh token was revoked" };
            }

            // Revoke the old token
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

            if (_memoryCache.TryGetValue($"REG_OTP_{request.Email}", out string? cachedOtp))
            {
                if (cachedOtp == request.OtpCode)
                {
                    // OTP is valid, activate the user
                    user.IsEmailVerified = true;
                    user.IsActive = true;
                    await _userManager.UpdateAsync(user);

                    // Remove the OTP from cache
                    _memoryCache.Remove($"REG_OTP_{request.Email}");

                    // Now generate the JWT and Refresh Token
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
            }

            return new AuthResponseDto { IsSuccess = false, Message = "Invalid or expired OTP code." };
        }

        public async Task<AuthResponseDto> ChangePasswordAsync(Guid userId, ChangePasswordDto request)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) return new AuthResponseDto { IsSuccess = false, Message = "User not found" };

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
            {
                return new AuthResponseDto 
                { 
                    IsSuccess = false, 
                    Message = string.Join(", ", result.Errors.Select(e => e.Description)) 
                };
            }

            return new AuthResponseDto { IsSuccess = true, Message = "Password changed successfully." };
        }

        public async Task<bool> ForgetPasswordAsync(ForgetPasswordDto request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null) return false;

            // Generate a 4-digit OTP
            var otp = new Random().Next(1000, 9999).ToString();

            // Store in memory cache for 10 minutes
            _memoryCache.Set($"OTP_{request.Email}", otp, TimeSpan.FromMinutes(10));

            // Send Email
            await _emailService.SendEmailAsync(request.Email, "Reset Your Password - Rafiq", $"Your OTP code is: {otp}");

            return true;
        }

        public async Task<bool> VerifyOtpAsync(VerifyOtpDto request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null) return false;

            if (_memoryCache.TryGetValue($"OTP_{request.Email}", out string cachedOtp))
            {
                if (cachedOtp == request.OtpCode)
                {
                    // To prevent immediate reuse slightly, keep an indicator that OTP was verified
                    _memoryCache.Set($"OTP_VERIFIED_{request.Email}", true, TimeSpan.FromMinutes(10));
                    _memoryCache.Remove($"OTP_{request.Email}"); // Remove OTP so it cannot be reused
                    return true;
                }
            }
            return false;
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordDto request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null) return false;

            // Check if OTP was verified
            if (_memoryCache.TryGetValue($"OTP_VERIFIED_{request.Email}", out bool isVerified) && isVerified)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var result = await _userManager.ResetPasswordAsync(user, token, request.NewPassword);
                
                if (result.Succeeded)
                {
                    _memoryCache.Remove($"OTP_VERIFIED_{request.Email}");
                    return true;
                }
            }
            return false;
        }

        public async Task<bool> LogoutAsync(Guid userId)
        {
            // Usually jwt token removal is done on client side.
            // But we can mark all refresh tokens as revoked.
            var tokens = await _refreshTokenRepository.GetAllTokensByUserIdAsync(userId);
            var userTokens = tokens.Where(t => t.IsActive).ToList();
            
            foreach(var token in userTokens)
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
                var errors = string.Join(", ", addResult.Errors.Select(e => e.Description));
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
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            
            foreach (var role in roles.Where(r => !string.IsNullOrWhiteSpace(r)).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }


            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.DurationInMinutes),
                signingCredentials: creds
            );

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
                ValidateLifetime = false, // we want to get claims from expired token
                ValidIssuer = _jwtSettings.Issuer,
                ValidAudience = _jwtSettings.Audience
            };


            //here i am trying to validate the token using the token handler and the validation parameters.
            //If the token is valid, it will return the claims principal.
            //If the token is invalid, it will throw an exception which I catch and return null.
            //I also check if the token is a JWT token and if the signing algorithm is HMAC SHA256, if not I return null.
            //because token can pass validation but still be invalid if it is not a JWT token or if it is signed with a different algorithm than expected.
            try
            {
                //the principal here is the claims principal that contains the claims from the token if the token is valid.
                //the principal here is used to generate a new token with the same claims but a new expiry time.
                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken validatedToken);
                var jwtToken = validatedToken as JwtSecurityToken;
                var expectedAlgorithm = SecurityAlgorithms.HmacSha256;
                if (jwtToken == null || !jwtToken.Header.Alg.Equals(expectedAlgorithm, StringComparison.InvariantCultureIgnoreCase)) return null;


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
