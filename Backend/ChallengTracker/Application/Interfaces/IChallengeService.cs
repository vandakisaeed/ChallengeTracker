using ChallengTracker.Dtos.Challenges;

namespace ChallengTracker.Application.Interfaces
{
    public interface IChallengeService
    {
        Task<ChallengeResponse> CreateAsync(CreateChallengeRequest request, int ownerId);
        Task<IEnumerable<ChallengeResponse>> ListAsync(int? viewerId = null, string? visibility = null, string? status = null);
        Task<ChallengeResponse?> GetByIdAsync(int id);
        Task StartAsync(int challengeId, int ownerId);
        Task CompleteAsync(int challengeId, int ownerId);
        Task<ChallengeResponse> UpdateAsync(int challengeId, UpdateChallengeRequest request, int ownerId);
        Task DeleteAsync(int challengeId, int ownerId);
        Task ChangeStatusAsync(int challengeId, string status, int ownerId);
        Task JoinAsync(int challengeId, int userId);
    }
}
