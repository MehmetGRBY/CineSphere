namespace CineSphere.Api.DTOs
{
    public class CreateFollowDto
    {
        public int FollowerId { get; set; }

        public int FollowingId { get; set; }
    }
}