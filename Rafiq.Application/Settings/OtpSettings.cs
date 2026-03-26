namespace Rafiq.Application.Settings
{
    public class OtpSettings
    {
        public int CodeLength { get; set; } = 4;
        public int ResendCooldownSeconds { get; set; } = 60;
        public int MaxSendAttemptsPerHour { get; set; } = 5;
        public int RegistrationExpirationMinutes { get; set; } = 15;
        public int PasswordResetExpirationMinutes { get; set; } = 10;
        public int PasswordResetVerificationWindowMinutes { get; set; } = 10;
    }
}
