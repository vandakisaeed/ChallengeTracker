namespace ChallengTracker.Infrastructure.Auth
{
    public class JwtSettings
    {
        public string Issuer { get; set; } = "ChallengeTracker";
        public string Audience { get; set; } = "ChallengeTrackerClient";
        public string Secret { get; set; } = "please-change-this-development-secret";
        public int ExpiryMinutes { get; set; } = 60 * 24; // 24 hours
    }
}
