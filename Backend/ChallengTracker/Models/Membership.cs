using System;

namespace ChallengTracker.Models
{
    public enum MembershipStatus
    {
        Pending,
        Active,
        Left
    }

    public class Membership
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public int ChallengeId { get; set; }
        public Challenge? Challenge { get; set; }
        public MembershipStatus Status { get; set; } = MembershipStatus.Pending;
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    }
}
