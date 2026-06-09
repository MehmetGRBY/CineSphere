using CineSphere.Api.Data;
using CineSphere.Api.DTOs;
using CineSphere.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineSphere.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FollowsController : ControllerBase
    {
        private readonly CineSphereDbContext _context;

        public FollowsController(CineSphereDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult> FollowUser(CreateFollowDto request)
        {
            if (request.FollowerId == request.FollowingId)
            {
                return BadRequest("Kullanıcı kendisini takip edemez.");
            }

            var followerExists = await _context.Users.AnyAsync(u => u.Id == request.FollowerId);
            var followingExists = await _context.Users.AnyAsync(u => u.Id == request.FollowingId);

            if (!followerExists || !followingExists)
            {
                return BadRequest("Kullanıcı bulunamadı.");
            }

            var alreadyFollowing = await _context.Follows
                .AnyAsync(f => f.FollowerId == request.FollowerId && f.FollowingId == request.FollowingId);

            if (alreadyFollowing)
            {
                return BadRequest("Bu kullanıcı zaten takip ediliyor.");
            }

            var follow = new Follow
            {
                FollowerId = request.FollowerId,
                FollowingId = request.FollowingId,
                CreatedAt = DateTime.Now
            };

            _context.Follows.Add(follow);
            await _context.SaveChangesAsync();

            return Ok("Kullanıcı takip edildi.");
        }

        [HttpDelete]
        public async Task<ActionResult> UnfollowUser(CreateFollowDto request)
        {
            var follow = await _context.Follows
                .FirstOrDefaultAsync(f =>
                    f.FollowerId == request.FollowerId &&
                    f.FollowingId == request.FollowingId);

            if (follow == null)
            {
                return NotFound("Takip kaydı bulunamadı.");
            }

            _context.Follows.Remove(follow);
            await _context.SaveChangesAsync();

            return Ok("Takipten çıkıldı.");
        }

        [HttpGet("following/{userId}")]
        public async Task<ActionResult<List<FollowUserDto>>> GetFollowing(int userId)
        {
            var following = await _context.Follows
                .Where(f => f.FollowerId == userId)
                .Join(
                    _context.Users,
                    follow => follow.FollowingId,
                    user => user.Id,
                    (follow, user) => new FollowUserDto
                    {
                        Id = user.Id,
                        Username = user.Username,
                        ProfileImageUrl = user.ProfileImageUrl,
                        FollowedAt = follow.CreatedAt
                    }
                )
                .OrderBy(u => u.Username)
                .ToListAsync();

            return Ok(following);
        }

        [HttpGet("followers/{userId}")]
        public async Task<ActionResult<List<FollowUserDto>>> GetFollowers(int userId)
        {
            var followers = await _context.Follows
                .Where(f => f.FollowingId == userId)
                .Join(
                    _context.Users,
                    follow => follow.FollowerId,
                    user => user.Id,
                    (follow, user) => new FollowUserDto
                    {
                        Id = user.Id,
                        Username = user.Username,
                        ProfileImageUrl = user.ProfileImageUrl,
                        FollowedAt = follow.CreatedAt
                    }
                )
                .OrderBy(u => u.Username)
                .ToListAsync();

            return Ok(followers);
        }
    }
}