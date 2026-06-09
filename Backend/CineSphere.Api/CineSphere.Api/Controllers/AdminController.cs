using CineSphere.Api.Data;
using CineSphere.Api.DTOs;
using CineSphere.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineSphere.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly CineSphereDbContext _context;

        public AdminController(CineSphereDbContext context)
        {
            _context = context;
        }

        [HttpGet("dashboard")]
        public async Task<ActionResult<AdminDashboardDto>> GetDashboard()
        {
            var dashboard = new AdminDashboardDto
            {
                TotalUsers = await _context.Users.CountAsync(),
                TotalMovies = await _context.Movies.CountAsync(),
                TotalReviews = await _context.Reviews.CountAsync(),
                TotalComments = await _context.ReviewComments.CountAsync(),
                TotalFavorites = await _context.Favorites.CountAsync(),
                TotalFollows = await _context.Follows.CountAsync()
            };

            return Ok(dashboard);
        }

        [HttpGet("users")]
        public async Task<ActionResult<List<UserProfileDto>>> GetUsers()
        {
            var users = await _context.Users
                .OrderBy(u => u.Username)
                .Select(u => new UserProfileDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    Role = u.Role,
                    Bio = u.Bio,
                    ProfileImageUrl = u.ProfileImageUrl,
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();

            return Ok(users);
        }

        [HttpGet("users/{id}")]
        public async Task<ActionResult<UserProfileDto>> GetUserById(int id)
        {
            var user = await _context.Users
                .Where(u => u.Id == id)
                .Select(u => new UserProfileDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    Role = u.Role,
                    Bio = u.Bio,
                    ProfileImageUrl = u.ProfileImageUrl,
                    CreatedAt = u.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound("Kullanıcı bulunamadı.");
            }

            return Ok(user);
        }

        [HttpPut("users/{id}/role")]
        public async Task<ActionResult> UpdateUserRole(int id, UpdateUserRoleDto request)
        {
            if (request.Role != "User" && request.Role != "Admin")
            {
                return BadRequest("Role sadece 'User' veya 'Admin' olabilir.");
            }

            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound("Kullanıcı bulunamadı.");
            }

            user.Role = request.Role;
            await _context.SaveChangesAsync();

            return Ok("Kullanıcı rolü güncellendi.");
        }

        [HttpPost("movies")]
        public async Task<ActionResult> CreateMovie(CreateMovieDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest("Başlık boş olamaz.");
            }

            if (request.Type != "Movie" && request.Type != "Series")
            {
                return BadRequest("Type sadece 'Movie' veya 'Series' olabilir.");
            }

            var movie = new Movie
            {
                Title = request.Title,
                Description = request.Description,
                ReleaseYear = request.ReleaseYear,
                PosterUrl = request.PosterUrl,
                Type = request.Type,
                Genre = request.Genre,
                Director = request.Director,
                MainCast = request.MainCast,
                ImdbRating = request.ImdbRating,
                ImdbUrl = request.ImdbUrl,
                CreatedAt = DateTime.Now
            };

            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();

            return Ok("Film/dizi başarıyla eklendi.");
        }

        [HttpPut("movies/{id}")]
        public async Task<ActionResult> UpdateMovie(int id, CreateMovieDto request)
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
            {
                return NotFound("Film/dizi bulunamadı.");
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest("Başlık boş olamaz.");
            }

            if (request.Type != "Movie" && request.Type != "Series")
            {
                return BadRequest("Type sadece 'Movie' veya 'Series' olabilir.");
            }

            movie.Title = request.Title;
            movie.Description = request.Description;
            movie.ReleaseYear = request.ReleaseYear;
            movie.PosterUrl = request.PosterUrl;
            movie.Type = request.Type;
            movie.Genre = request.Genre;
            movie.Director = request.Director;
            movie.MainCast = request.MainCast;
            movie.ImdbRating = request.ImdbRating;
            movie.ImdbUrl = request.ImdbUrl;

            await _context.SaveChangesAsync();

            return Ok("Film/dizi başarıyla güncellendi.");
        }

        [HttpGet("reviews")]
        public async Task<ActionResult<List<ReviewDto>>> GetAllReviews()
        {
            var reviews = await _context.Reviews
                .Join(
                    _context.Users,
                    review => review.UserId,
                    user => user.Id,
                    (review, user) => new { review, user }
                )
                .Join(
                    _context.Movies,
                    combined => combined.review.MovieId,
                    movie => movie.Id,
                    (combined, movie) => new ReviewDto
                    {
                        Id = combined.review.Id,
                        UserId = combined.review.UserId,
                        Username = combined.user.Username,
                        MovieId = combined.review.MovieId,
                        MovieTitle = movie.Title,
                        Rating = combined.review.Rating,
                        ReviewText = combined.review.ReviewText,
                        Visibility = combined.review.Visibility,
                        CreatedAt = combined.review.CreatedAt
                    }
                )
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return Ok(reviews);
        }

        [HttpPut("reviews/{id}/hide")]
        public async Task<ActionResult> HideReview(int id)
        {
            var review = await _context.Reviews.FindAsync(id);

            if (review == null)
            {
                return NotFound("İnceleme bulunamadı.");
            }

            review.IsDeleted = true;
            await _context.SaveChangesAsync();

            return Ok("İnceleme gizlendi.");
        }

        [HttpPut("reviews/{id}/restore")]
        public async Task<ActionResult> RestoreReview(int id)
        {
            var review = await _context.Reviews.FindAsync(id);

            if (review == null)
            {
                return NotFound("İnceleme bulunamadı.");
            }

            review.IsDeleted = false;
            await _context.SaveChangesAsync();

            return Ok("İnceleme tekrar görünür yapıldı.");
        }

        [HttpGet("comments")]
        public async Task<ActionResult<List<CommentDto>>> GetAllComments()
        {
            var comments = await _context.ReviewComments
                .Join(
                    _context.Users,
                    comment => comment.UserId,
                    user => user.Id,
                    (comment, user) => new CommentDto
                    {
                        Id = comment.Id,
                        ReviewId = comment.ReviewId,
                        UserId = comment.UserId,
                        Username = user.Username,
                        CommentText = comment.CommentText,
                        CreatedAt = comment.CreatedAt
                    }
                )
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return Ok(comments);
        }

        [HttpPut("comments/{id}/hide")]
        public async Task<ActionResult> HideComment(int id)
        {
            var comment = await _context.ReviewComments.FindAsync(id);

            if (comment == null)
            {
                return NotFound("Yorum bulunamadı.");
            }

            comment.IsDeleted = true;
            await _context.SaveChangesAsync();

            return Ok("Yorum gizlendi.");
        }

        [HttpPut("comments/{id}/restore")]
        public async Task<ActionResult> RestoreComment(int id)
        {
            var comment = await _context.ReviewComments.FindAsync(id);

            if (comment == null)
            {
                return NotFound("Yorum bulunamadı.");
            }

            comment.IsDeleted = false;
            await _context.SaveChangesAsync();

            return Ok("Yorum tekrar görünür yapıldı.");
        }


    }
}