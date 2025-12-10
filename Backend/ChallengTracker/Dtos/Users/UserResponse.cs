namespace ChallengTracker.Dtos.Users
{
    public class UserResponse
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}
