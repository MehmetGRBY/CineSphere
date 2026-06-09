namespace CineSphere.Api.DTOs
{
    public class AdminDashboardDto
    {
        public int TotalUsers { get; set; }

        public int TotalMovies { get; set; }

        public int TotalReviews { get; set; }

        public int TotalComments { get; set; }

        public int TotalFavorites { get; set; }

        public int TotalFollows { get; set; }
    }
}