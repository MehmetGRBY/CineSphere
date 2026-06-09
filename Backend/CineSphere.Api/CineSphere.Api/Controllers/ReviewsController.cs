using CineSphere.Api.Data;
using CineSphere.Api.DTOs;
using CineSphere.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineSphere.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly CineSphereDbContext _context;

        public ReviewsController(CineSphereDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult> CreateReview(CreateReviewDto request)
        {
            if (request.Rating < 1 || request.Rating > 10)
            {
                return BadRequest("Puan 1 ile 10 arasında olmalıdır.");
            }

            if (request.Visibility != "Public" && request.Visibility != "FollowersOnly")
            {
                return BadRequest("Visibility sadece 'Public' veya 'FollowersOnly' olabilir.");
            }

            var userExists = await _context.Users.AnyAsync(u => u.Id == request.UserId);
            var movieExists = await _context.Movies.AnyAsync(m => m.Id == request.MovieId);

            if (!userExists)
            {
                return BadRequest("Kullanıcı bulunamadı.");
            }

            if (!movieExists)
            {
                return BadRequest("Film/dizi bulunamadı.");
            }

            var review = new Review
            {
                UserId = request.UserId,
                MovieId = request.MovieId,
                Rating = request.Rating,
                ReviewText = request.ReviewText,
                Visibility = request.Visibility,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return Ok("İnceleme başarıyla oluşturuldu.");
        }

        [HttpGet("movie/{movieId}")]
        public async Task<ActionResult<List<ReviewDto>>> GetReviewsByMovie(int movieId)
        {
            var reviews = await _context.Reviews
                .Where(r => r.MovieId == movieId && !r.IsDeleted)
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

        [HttpGet("feed")]
        public async Task<ActionResult<List<ReviewDto>>> GetPublicFeed()
        {
            var reviews = await _context.Reviews
                .Where(r => r.Visibility == "Public" && !r.IsDeleted)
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

        [HttpGet("following-feed/{userId}")]
        public async Task<ActionResult<List<ReviewDto>>> GetFollowingFeed(int userId)
        {
            var followingIds = await _context.Follows
                .Where(f => f.FollowerId == userId)
                .Select(f => f.FollowingId)
                .ToListAsync();

            var reviews = await _context.Reviews
                .Where(r => followingIds.Contains(r.UserId) && !r.IsDeleted)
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
    }
}