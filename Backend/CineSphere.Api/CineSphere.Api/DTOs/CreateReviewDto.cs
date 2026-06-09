namespace CineSphere.Api.DTOs
{
    public class CreateReviewDto
    {
        public int UserId { get; set; }

        public int MovieId { get; set; }

        public int Rating { get; set; }

        public string? ReviewText { get; set; }

        public string Visibility { get; set; } = "Public";
    }
}