using System;

namespace ChallengTracker.Dtos.Challenges
{
    public class UpdateChallengeRequest
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string Visibility { get; set; } = "Public";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
