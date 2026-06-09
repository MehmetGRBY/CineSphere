namespace CineSphere.Api.DTOs
{
    public class UpdateUserProfileDto
    {
        public string Username { get; set; } = string.Empty;

        public string? Bio { get; set; }

        public string? ProfileImageUrl { get; set; }
    }
}