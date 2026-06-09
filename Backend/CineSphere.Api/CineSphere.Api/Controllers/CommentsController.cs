using CineSphere.Api.Data;
using CineSphere.Api.DTOs;
using CineSphere.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineSphere.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly CineSphereDbContext _context;

        public CommentsController(CineSphereDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult> CreateComment(CreateCommentDto request)
        {
            var reviewExists = await _context.Reviews.AnyAsync(r => r.Id == request.ReviewId);
            var userExists = await _context.Users.AnyAsync(u => u.Id == request.UserId);

            if (!reviewExists)
            {
                return BadRequest("İnceleme bulunamadı.");
            }

            if (!userExists)
            {
                return BadRequest("Kullanıcı bulunamadı.");
            }

            if (string.IsNullOrWhiteSpace(request.CommentText))
            {
                return BadRequest("Yorum boş olamaz.");
            }

            var comment = new ReviewComment
            {
                ReviewId = request.ReviewId,
                UserId = request.UserId,
                CommentText = request.CommentText,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            };

            _context.ReviewComments.Add(comment);
            await _context.SaveChangesAsync();

            return Ok("Yorum başarıyla eklendi.");
        }

        [HttpGet("review/{reviewId}")]
        public async Task<ActionResult<List<CommentDto>>> GetCommentsByReview(int reviewId)
        {
            var comments = await _context.ReviewComments
                .Where(c => c.ReviewId == reviewId && !c.IsDeleted)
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
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();

            return Ok(comments);
        }
    }
}