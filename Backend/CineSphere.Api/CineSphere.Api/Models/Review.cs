namespace CineSphere.Api.Models
{
    public class Review
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int MovieId { get; set; }

        public int Rating { get; set; }

        public string? ReviewText { get; set; }

        public string Visibility { get; set; } = "Public";

        public DateTime CreatedAt { get; set; }

        public bool IsDeleted { get; set; }
    }
}