using Rafiq.Application.DTOs.Auth;
using Rafiq.Domain.Entities.Users;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IOtpService
    {
        Task<OtpSendResult> StartOtpChallengeAsync(ApplicationUser user, OtpPurpose purpose);
        Task<OtpSendResult> ResendOtpAsync(string identifier, OtpPurpose purpose);
        Task<OtpVerificationResult> VerifyOtpAsync(string identifier, string otpCode, OtpPurpose purpose);
        bool IsPasswordResetVerified(ApplicationUser user);
        void ClearPasswordResetVerification(ApplicationUser user);
    }
}
