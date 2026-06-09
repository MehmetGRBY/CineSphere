namespace CineSphere.Api.DTOs
{
    public class CreateCommentDto
    {
        public int ReviewId { get; set; }

        public int UserId { get; set; }

        public string CommentText { get; set; } = string.Empty;
    }
}