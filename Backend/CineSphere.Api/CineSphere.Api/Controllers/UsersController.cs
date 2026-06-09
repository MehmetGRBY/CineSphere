using CineSphere.Api.Data;
using CineSphere.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace CineSphere.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly CineSphereDbContext _context;

        public UsersController(CineSphereDbContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<UserProfileDto>> GetUserProfile(int id)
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
                return NotFound();
            }

            return Ok(user);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateUserProfile(int id, UpdateUserProfileDto request)
        {
            var loggedInUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (loggedInUserId != id.ToString())
            {
                return Forbid();
            }

            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            user.Username = request.Username;
            user.Bio = request.Bio;
            user.ProfileImageUrl = request.ProfileImageUrl;

            await _context.SaveChangesAsync();

            return Ok("Profil başarıyla güncellendi.");
        }

        [HttpGet]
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

        [HttpGet("{id}/stats")]
        public async Task<ActionResult<UserStatsDto>> GetUserStats(int id)
        {
            var userExists = await _context.Users.AnyAsync(u => u.Id == id);

            if (!userExists)
            {
                return NotFound("Kullanıcı bulunamadı.");
            }

            var stats = new UserStatsDto
            {
                FollowersCount = await _context.Follows.CountAsync(f => f.FollowingId == id),
                FollowingCount = await _context.Follows.CountAsync(f => f.FollowerId == id),
                ReviewsCount = await _context.Reviews.CountAsync(r => r.UserId == id && !r.IsDeleted)
            };

            return Ok(stats);
        }

    }
}