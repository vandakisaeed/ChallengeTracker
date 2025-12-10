using System;

namespace ChallengTracker.Models
{
    public class ProgressEntry
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public int ChallengeId { get; set; }
        public Challenge? Challenge { get; set; }
        public decimal Amount { get; set; }
        public string? Note { get; set; }
        public DateTime LoggedAt { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastModifiedAt { get; set; }
    }
}
