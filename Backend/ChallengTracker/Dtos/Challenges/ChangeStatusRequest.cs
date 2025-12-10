namespace ChallengTracker.Dtos.Challenges
{
    public class ChangeStatusRequest
    {
        public string Status { get; set; } = null!; // Open, Running, Completed
    }
}
