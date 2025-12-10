using ChallengTracker.Dtos.Users;

namespace ChallengTracker.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserResponse?> GetByIdAsync(int id);
        Task<IEnumerable<UserResponse>> ListAsync();
    }
}
