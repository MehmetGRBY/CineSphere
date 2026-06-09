namespace CineSphere.Api.DTOs
{
    public class CreateWatchlistDto
    {
        public int UserId { get; set; }

        public int MovieId { get; set; }

        public string Status { get; set; } = "WantToWatch";
    }
}