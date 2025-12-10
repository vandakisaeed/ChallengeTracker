using System;

namespace ChallengTracker.Dtos.Challenges
{
    public class CreateChallengeRequest
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string Visibility { get; set; } = "Public"; // Public or Private
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
