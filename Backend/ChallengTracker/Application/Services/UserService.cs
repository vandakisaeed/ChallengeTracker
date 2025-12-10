using ChallengTracker.Application.Interfaces;
using ChallengTracker.Dtos.Users;
using ChallengTracker.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ChallengTracker.Application.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;
        public UserService(AppDbContext db) => _db = db;

        public async Task<UserResponse?> GetByIdAsync(int id)
        {
            var u = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (u == null) return null;
            return new UserResponse { Id = u.Id, DisplayName = u.DisplayName, Email = u.Email };
        }

        public async Task<IEnumerable<UserResponse>> ListAsync()
        {
            return await _db.Users.AsNoTracking()
                .Select(u => new UserResponse { Id = u.Id, DisplayName = u.DisplayName, Email = u.Email })
                .ToListAsync();
        }
    }
}
