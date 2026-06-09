namespace CineSphere.Api.Models
{
    public class ReviewComment
    {
        public int Id { get; set; }

        public int ReviewId { get; set; }

        public int UserId { get; set; }

        public string CommentText { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public bool IsDeleted { get; set; }
    }
}