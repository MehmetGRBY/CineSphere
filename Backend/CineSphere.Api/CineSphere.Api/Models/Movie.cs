namespace CineSphere.Api.Models
{
    public class Movie
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int? ReleaseYear { get; set; }

        public string? PosterUrl { get; set; }

        public string Type { get; set; } = string.Empty;

        public string? Genre { get; set; }

        public string? Director { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? MainCast { get; set; }

        public decimal? ImdbRating { get; set; }

        public string? ImdbUrl { get; set; }
    }
}