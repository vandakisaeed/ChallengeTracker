using System;

namespace ChallengTracker.Dtos.Challenges
{
    public class ChallengeResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int OwnerId { get; set; }
        public string Visibility { get; set; } = "Public";
        public string Status { get; set; } = "Open";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
