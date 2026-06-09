namespace CineSphere.Api.Models
{
    public class Watchlist
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int MovieId { get; set; }

        public string Status { get; set; } = "WantToWatch";

        public DateTime CreatedAt { get; set; }
    }
}