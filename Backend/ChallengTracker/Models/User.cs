using System;
using System.Collections.Generic;

namespace ChallengTracker.Models
{
    public class User
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Membership>? Memberships { get; set; }
        public ICollection<ProgressEntry>? ProgressEntries { get; set; }
    }
}
