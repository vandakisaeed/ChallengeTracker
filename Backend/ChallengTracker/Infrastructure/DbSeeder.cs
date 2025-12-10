using ChallengTracker.Models;

namespace ChallengTracker.Infrastructure
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (db.Users.Any()) return; // already seeded

            var pwHasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();

            var user1 = new User { DisplayName = "Alice", Email = "alice@example.com" };
            user1.PasswordHash = pwHasher.HashPassword(user1, "Password123!");
            var user2 = new User { DisplayName = "Bob", Email = "bob@example.com" };
            user2.PasswordHash = pwHasher.HashPassword(user2, "Password123!");

            db.Users.AddRange(user1, user2);
            db.SaveChanges();

            var challenge = new Challenge
            {
                Title = "Read 100 pages",
                Description = "Read 100 pages this week",
                OwnerId = user1.Id,
                Visibility = ChallengeVisibility.Public,
                Status = ChallengeStatus.Open,
                StartDate = DateTime.UtcNow.Date,
                EndDate = DateTime.UtcNow.Date.AddDays(7)
            };

            db.Challenges.Add(challenge);
            db.SaveChanges();

            var membership = new Membership
            {
                UserId = user2.Id,
                ChallengeId = challenge.Id,
                Status = MembershipStatus.Active
            };

            db.Memberships.Add(membership);
            db.SaveChanges();
        }
    }
}
