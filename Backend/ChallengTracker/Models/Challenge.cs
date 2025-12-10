using System;
using System.Collections.Generic;

namespace ChallengTracker.Models
{
    public enum ChallengeVisibility
    {
        Public,
        Private
    }

    public enum ChallengeStatus
    {
        Open,
        Running,
        Completed
    }

    public class Challenge
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int OwnerId { get; set; }
        public User? Owner { get; set; }
        public ChallengeVisibility Visibility { get; set; } = ChallengeVisibility.Public;
        public ChallengeStatus Status { get; set; } = ChallengeStatus.Open;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Membership>? Memberships { get; set; }
        public ICollection<ProgressEntry>? ProgressEntries { get; set; }
    }
}
