namespace CineSphere.Api.DTOs
{
    public class FollowUserDto
    {
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;

        public string? ProfileImageUrl { get; set; }

        public DateTime FollowedAt { get; set; }
    }
}