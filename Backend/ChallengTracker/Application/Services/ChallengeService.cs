using ChallengTracker.Application.Interfaces;
using ChallengTracker.Dtos.Challenges;
using ChallengTracker.Infrastructure;
using ChallengTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace ChallengTracker.Application.Services
{
    public class ChallengeService : IChallengeService
    {
        private readonly AppDbContext _db;
        public ChallengeService(AppDbContext db) => _db = db;

        public async Task<ChallengeResponse> CreateAsync(CreateChallengeRequest request, int ownerId)
        {
            if (request.EndDate < request.StartDate) throw new InvalidOperationException("EndDate must be after StartDate");

            var visibility = request.Visibility?.ToLower() == "private" ? ChallengeVisibility.Private : ChallengeVisibility.Public;

            var challenge = new Challenge
            {
                Title = request.Title,
                Description = request.Description,
                OwnerId = ownerId,
                Visibility = visibility,
                Status = ChallengeStatus.Open,
                StartDate = request.StartDate,
                EndDate = request.EndDate
            };

            _db.Challenges.Add(challenge);
            await _db.SaveChangesAsync();

            return Map(challenge);
        }

        public async Task<IEnumerable<ChallengeResponse>> ListAsync(int? viewerId = null, string? visibility = null, string? status = null)
        {
            var q = _db.Challenges.AsNoTracking().AsQueryable();
            if (viewerId.HasValue)
            {
                // show challenges owned by the viewer or public challenges
                var vid = viewerId.Value;
                q = q.Where(c => c.OwnerId == vid || c.Visibility == ChallengeVisibility.Public);
            }
            if (!string.IsNullOrWhiteSpace(visibility))
            {
                if (visibility.Equals("public", StringComparison.OrdinalIgnoreCase)) q = q.Where(c => c.Visibility == ChallengeVisibility.Public);
                if (visibility.Equals("private", StringComparison.OrdinalIgnoreCase)) q = q.Where(c => c.Visibility == ChallengeVisibility.Private);
            }
            if (!string.IsNullOrWhiteSpace(status))
            {
                if (status.Equals("open", StringComparison.OrdinalIgnoreCase)) q = q.Where(c => c.Status == ChallengeStatus.Open);
                if (status.Equals("running", StringComparison.OrdinalIgnoreCase)) q = q.Where(c => c.Status == ChallengeStatus.Running);
                if (status.Equals("completed", StringComparison.OrdinalIgnoreCase)) q = q.Where(c => c.Status == ChallengeStatus.Completed);
            }

            var entities = await q.ToListAsync();
            return entities.Select(Map).ToList();
        }

        public async Task<ChallengeResponse?> GetByIdAsync(int id)
        {
            var c = await _db.Challenges.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return c == null ? null : Map(c);
        }

        public async Task StartAsync(int challengeId, int ownerId)
        {
            var c = await _db.Challenges.FirstOrDefaultAsync(x => x.Id == challengeId);
            if (c == null) throw new InvalidOperationException("Not found");
            if (c.OwnerId != ownerId) throw new UnauthorizedAccessException("Only owner can start the challenge");
            if (c.Status != ChallengeStatus.Open) throw new InvalidOperationException("Challenge must be in Open status to start");

            var now = DateTime.UtcNow.Date;
            if (now < c.StartDate.Date || now > c.EndDate.Date) throw new InvalidOperationException("Cannot start outside the challenge window");

            c.Status = ChallengeStatus.Running;
            await _db.SaveChangesAsync();
        }

        public async Task CompleteAsync(int challengeId, int ownerId)
        {
            var c = await _db.Challenges.FirstOrDefaultAsync(x => x.Id == challengeId);
            if (c == null) throw new InvalidOperationException("Not found");
            if (c.OwnerId != ownerId) throw new UnauthorizedAccessException("Only owner can complete the challenge");
            if (c.Status != ChallengeStatus.Running) throw new InvalidOperationException("Challenge must be Running to complete");

            var now = DateTime.UtcNow.Date;
            if (now < c.StartDate.Date || now > c.EndDate.Date) throw new InvalidOperationException("Cannot complete outside the challenge window");

            c.Status = ChallengeStatus.Completed;
            await _db.SaveChangesAsync();
        }

        public async Task<ChallengeResponse> UpdateAsync(int challengeId, Dtos.Challenges.UpdateChallengeRequest request, int ownerId)
        {
            var c = await _db.Challenges.FirstOrDefaultAsync(x => x.Id == challengeId);
            if (c == null) throw new InvalidOperationException("Not found");
            if (c.OwnerId != ownerId) throw new UnauthorizedAccessException("Only owner can edit the challenge");
            if (request.EndDate < request.StartDate) throw new InvalidOperationException("EndDate must be after StartDate");

            c.Title = request.Title;
            c.Description = request.Description;
            c.Visibility = request.Visibility?.ToLower() == "private" ? ChallengeVisibility.Private : ChallengeVisibility.Public;
            c.StartDate = request.StartDate;
            c.EndDate = request.EndDate;

            await _db.SaveChangesAsync();
            return Map(c);
        }

        public async Task DeleteAsync(int challengeId, int ownerId)
        {
            var c = await _db.Challenges.FirstOrDefaultAsync(x => x.Id == challengeId);
            if (c == null) throw new InvalidOperationException("Not found");
            if (c.OwnerId != ownerId) throw new UnauthorizedAccessException("Only owner can delete the challenge");

            _db.Challenges.Remove(c);
            await _db.SaveChangesAsync();
        }

        public async Task ChangeStatusAsync(int challengeId, string status, int ownerId)
        {
            var c = await _db.Challenges.FirstOrDefaultAsync(x => x.Id == challengeId);
            if (c == null) throw new InvalidOperationException("Not found");
            if (c.OwnerId != ownerId) throw new UnauthorizedAccessException("Only owner can change the status");

            if (string.Equals(status, "Open", StringComparison.OrdinalIgnoreCase)) c.Status = ChallengeStatus.Open;
            else if (string.Equals(status, "Running", StringComparison.OrdinalIgnoreCase) || string.Equals(status, "InProgress", StringComparison.OrdinalIgnoreCase)) c.Status = ChallengeStatus.Running;
            else if (string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase) || string.Equals(status, "Done", StringComparison.OrdinalIgnoreCase)) c.Status = ChallengeStatus.Completed;
            else throw new InvalidOperationException("Unknown status");

            await _db.SaveChangesAsync();
        }

        public async Task JoinAsync(int challengeId, int userId)
        {
            var c = await _db.Challenges.Include(x => x.Memberships).FirstOrDefaultAsync(x => x.Id == challengeId);
            if (c == null) throw new InvalidOperationException("Not found");
            if (c.Visibility != ChallengeVisibility.Public) throw new InvalidOperationException("Only public challenges can be joined");
            if (c.OwnerId == userId) throw new InvalidOperationException("Owner already has the challenge");

            var exists = c.Memberships?.Any(m => m.UserId == userId && m.Status == MembershipStatus.Active) ?? false;
            if (exists) throw new InvalidOperationException("Already joined");

            var m = new Membership { UserId = userId, ChallengeId = challengeId, Status = MembershipStatus.Active };
            _db.Memberships.Add(m);
            await _db.SaveChangesAsync();
        }

        private static ChallengeResponse Map(Challenge c)
        {
            return new ChallengeResponse
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                OwnerId = c.OwnerId,
                Visibility = c.Visibility.ToString(),
                Status = c.Status.ToString(),
                StartDate = c.StartDate,
                EndDate = c.EndDate
            };
        }
    }
}
