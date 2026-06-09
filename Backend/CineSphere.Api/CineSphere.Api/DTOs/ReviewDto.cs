namespace CineSphere.Api.DTOs
{
    public class ReviewDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public int MovieId { get; set; }

        public string MovieTitle { get; set; } = string.Empty;

        public int Rating { get; set; }

        public string? ReviewText { get; set; }

        public string Visibility { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}