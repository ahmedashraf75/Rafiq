using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Auth;
using Rafiq.Application.Settings;
using Rafiq.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Rafiq.Application.Services.Auth
{
    public class OtpService : IOtpService
    {
        private readonly IUserAccountRepository _userAccountRepository;
        private readonly IMemoryCache _memoryCache;
        private readonly IEmailService _emailService;
        private readonly OtpSettings _otpSettings;
        private readonly PasswordHasher<string> _passwordHasher = new();

        public OtpService(
            IUserAccountRepository userAccountRepository,
            IMemoryCache memoryCache,
            IEmailService emailService,
            IOptions<OtpSettings> otpOptions)
        {
            _userAccountRepository = userAccountRepository;
            _memoryCache = memoryCache;
            _emailService = emailService;
            _otpSettings = otpOptions.Value;
        }

        public Task<OtpSendResult> StartOtpChallengeAsync(ApplicationUser user, OtpPurpose purpose)
        {
            return SendOtpInternalAsync(user, purpose);
        }

        public async Task<OtpSendResult> ResendOtpAsync(string identifier, OtpPurpose purpose)
        {
            var user = await _userAccountRepository.FindByIdentifierAsync(identifier);
            if (user == null)
            {
                return CreateSendFailure(
                    purpose,
                    OtpSendStatus.UserNotFound,
                    "No account was found for the provided identifier.");
            }

            return await SendOtpInternalAsync(user, purpose);
        }

        public async Task<OtpVerificationResult> VerifyOtpAsync(string identifier, string otpCode, OtpPurpose purpose)
        {
            var user = await _userAccountRepository.FindByIdentifierAsync(identifier);
            if (user == null)
            {
                return CreateVerificationFailure(
                    purpose,
                    OtpVerificationStatus.UserNotFound,
                    "No account was found for the provided identifier.");
            }

            if (purpose == OtpPurpose.Registration && user.IsEmailVerified)
            {
                return CreateVerificationFailure(
                    purpose,
                    OtpVerificationStatus.AlreadyVerified,
                    "Email is already verified. You can log in.");
            }

            if (purpose == OtpPurpose.PasswordReset && (!user.IsActive || !user.IsEmailVerified))
            {
                return CreateVerificationFailure(
                    purpose,
                    OtpVerificationStatus.AccountNotEligible,
                    "Password reset is available only for verified accounts.");
            }

            var sessionKey = GetSessionCacheKey(user.Id, purpose);
            if (!_memoryCache.TryGetValue(sessionKey, out OtpSession? session) || session == null)
            {
                return CreateVerificationFailure(
                    purpose,
                    OtpVerificationStatus.Expired,
                    "OTP has expired. Please request a new one.");
            }

            var now = DateTime.UtcNow;
            if (session.ExpiresAtUtc <= now)
            {
                _memoryCache.Remove(sessionKey);
                return CreateVerificationFailure(
                    purpose,
                    OtpVerificationStatus.Expired,
                    "OTP has expired. Please request a new one.");
            }

            var verificationResult = _passwordHasher.VerifyHashedPassword(
                user.Id.ToString(),
                session.OtpHash,
                otpCode);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                return CreateVerificationFailure(
                    purpose,
                    OtpVerificationStatus.InvalidCode,
                    "The OTP code you entered is invalid.");
            }

            _memoryCache.Remove(sessionKey);

            if (purpose == OtpPurpose.PasswordReset)
            {
                _memoryCache.Set(
                    GetVerifiedCacheKey(user.Id),
                    true,
                    TimeSpan.FromMinutes(_otpSettings.PasswordResetVerificationWindowMinutes));
            }

            return new OtpVerificationResult
            {
                IsSuccess = true,
                Status = OtpVerificationStatus.Verified,
                Purpose = purpose,
                Message = "OTP verified successfully."
            };
        }

        public bool IsPasswordResetVerified(ApplicationUser user)
        {
            return _memoryCache.TryGetValue(GetVerifiedCacheKey(user.Id), out bool verified) && verified;
        }

        public void ClearPasswordResetVerification(ApplicationUser user)
        {
            _memoryCache.Remove(GetVerifiedCacheKey(user.Id));
        }

        private async Task<OtpSendResult> SendOtpInternalAsync(ApplicationUser user, OtpPurpose purpose)
        {
            if (string.IsNullOrWhiteSpace(user.Email))
            {
                return CreateSendFailure(
                    purpose,
                    OtpSendStatus.DeliveryUnavailable,
                    "This account does not have a valid email destination for OTP delivery.");
            }

            if (purpose == OtpPurpose.Registration && user.IsEmailVerified)
            {
                return CreateSendFailure(
                    purpose,
                    OtpSendStatus.AlreadyVerified,
                    "Email is already verified. You can log in.");
            }

            if (purpose == OtpPurpose.PasswordReset && (!user.IsActive || !user.IsEmailVerified))
            {
                return CreateSendFailure(
                    purpose,
                    OtpSendStatus.AccountNotEligible,
                    "Password reset is available only for verified accounts.");
            }

            var now = DateTime.UtcNow;
            var sessionKey = GetSessionCacheKey(user.Id, purpose);
            var rateLimitKey = GetRateLimitCacheKey(user.Id, purpose);

            _memoryCache.TryGetValue(sessionKey, out OtpSession? existingSession);
            if (existingSession != null)
            {
                var cooldownEndsAtUtc = existingSession.LastSentAtUtc.AddSeconds(_otpSettings.ResendCooldownSeconds);
                if (cooldownEndsAtUtc > now)
                {
                    return CreateSendFailure(
                        purpose,
                        OtpSendStatus.CooldownActive,
                        $"Please wait {(int)Math.Ceiling((cooldownEndsAtUtc - now).TotalSeconds)} seconds before requesting another OTP.",
                        retryAfterSeconds: (int)Math.Ceiling((cooldownEndsAtUtc - now).TotalSeconds));
                }
            }

            var rateLimitState = _memoryCache.Get<OtpRateLimitState>(rateLimitKey) ?? new OtpRateLimitState();
            rateLimitState.SentAtUtc = rateLimitState.SentAtUtc
                .Where(timestamp => timestamp > now.AddHours(-1))
                .OrderBy(timestamp => timestamp)
                .ToList();

            if (rateLimitState.SentAtUtc.Count >= _otpSettings.MaxSendAttemptsPerHour)
            {
                var retryAfter = rateLimitState.SentAtUtc[0].AddHours(1) - now;
                return CreateSendFailure(
                    purpose,
                    OtpSendStatus.TooManyRequests,
                    "Too many OTP requests were made for this account. Please try again later.",
                    retryAfterSeconds: (int)Math.Ceiling(retryAfter.TotalSeconds));
            }

            var otpCode = GenerateOtpCode(_otpSettings.CodeLength);
            var otpHash = _passwordHasher.HashPassword(user.Id.ToString(), otpCode);
            var expiresAtUtc = now.AddMinutes(GetExpirationMinutes(purpose));
            var session = new OtpSession
            {
                OtpHash = otpHash,
                ExpiresAtUtc = expiresAtUtc,
                LastSentAtUtc = now
            };

            _memoryCache.Set(sessionKey, session, expiresAtUtc - now);

            rateLimitState.SentAtUtc.Add(now);
            _memoryCache.Set(rateLimitKey, rateLimitState, TimeSpan.FromHours(1));

            if (purpose == OtpPurpose.PasswordReset)
            {
                _memoryCache.Remove(GetVerifiedCacheKey(user.Id));
            }

            await _emailService.SendEmailAsync(
                user.Email,
                GetEmailSubject(purpose),
                GetEmailBody(purpose, otpCode));

            var message = existingSession == null
                ? "OTP sent successfully."
                : existingSession.ExpiresAtUtc <= now
                    ? "Previous OTP expired. A new OTP has been sent."
                    : "A new OTP has been sent successfully.";

            return new OtpSendResult
            {
                IsSuccess = true,
                Status = OtpSendStatus.Sent,
                Purpose = purpose,
                Message = message,
                ExpiresAtUtc = expiresAtUtc
            };
        }

        private int GetExpirationMinutes(OtpPurpose purpose)
        {
            return purpose == OtpPurpose.Registration
                ? _otpSettings.RegistrationExpirationMinutes
                : _otpSettings.PasswordResetExpirationMinutes;
        }

        private string GetEmailSubject(OtpPurpose purpose)
        {
            return purpose == OtpPurpose.Registration
                ? "Verify Your Email - Rafiq"
                : "Reset Your Password - Rafiq";
        }

        private string GetEmailBody(OtpPurpose purpose, string otpCode)
        {
            var validityMinutes = GetExpirationMinutes(purpose);

            return purpose == OtpPurpose.Registration
                ? $"Welcome to Rafiq! Your email verification code is: {otpCode}. It is valid for {validityMinutes} minutes."
                : $"Your Rafiq password reset code is: {otpCode}. It is valid for {validityMinutes} minutes.";
        }

        private static string GenerateOtpCode(int codeLength)
        {
            var upperBound = (int)Math.Pow(10, codeLength);
            var value = RandomNumberGenerator.GetInt32(0, upperBound);
            return value.ToString($"D{codeLength}");
        }

        private static string GetSessionCacheKey(Guid userId, OtpPurpose purpose)
        {
            return $"OTP_SESSION_{purpose}_{userId}";
        }

        private static string GetRateLimitCacheKey(Guid userId, OtpPurpose purpose)
        {
            return $"OTP_RATE_{purpose}_{userId}";
        }

        private static string GetVerifiedCacheKey(Guid userId)
        {
            return $"OTP_VERIFIED_PASSWORDRESET_{userId}";
        }

        private static OtpSendResult CreateSendFailure(
            OtpPurpose purpose,
            OtpSendStatus status,
            string message,
            int? retryAfterSeconds = null)
        {
            return new OtpSendResult
            {
                IsSuccess = false,
                Status = status,
                Purpose = purpose,
                Message = message,
                RetryAfterSeconds = retryAfterSeconds
            };
        }

        private static OtpVerificationResult CreateVerificationFailure(
            OtpPurpose purpose,
            OtpVerificationStatus status,
            string message)
        {
            return new OtpVerificationResult
            {
                IsSuccess = false,
                Status = status,
                Purpose = purpose,
                Message = message
            };
        }

        private sealed class OtpSession
        {
            public string OtpHash { get; init; } = string.Empty;
            public DateTime ExpiresAtUtc { get; init; }
            public DateTime LastSentAtUtc { get; init; }
        }

        private sealed class OtpRateLimitState
        {
            public List<DateTime> SentAtUtc { get; set; } = new();
        }
    }
}
