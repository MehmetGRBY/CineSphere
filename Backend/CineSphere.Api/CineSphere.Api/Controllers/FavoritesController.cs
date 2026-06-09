using CineSphere.Api.Data;
using CineSphere.Api.DTOs;
using CineSphere.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineSphere.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FavoritesController : ControllerBase
    {
        private readonly CineSphereDbContext _context;

        public FavoritesController(CineSphereDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult> AddFavorite(CreateFavoriteDto request)
        {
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

            var alreadyFavorite = await _context.Favorites
                .AnyAsync(f => f.UserId == request.UserId && f.MovieId == request.MovieId);

            if (alreadyFavorite)
            {
                return BadRequest("Bu içerik zaten favorilerde.");
            }

            var favorite = new Favorite
            {
                UserId = request.UserId,
                MovieId = request.MovieId,
                CreatedAt = DateTime.Now
            };

            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();

            return Ok("Favorilere eklendi.");
        }

        [HttpDelete]
        public async Task<ActionResult> RemoveFavorite(CreateFavoriteDto request)
        {
            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == request.UserId && f.MovieId == request.MovieId);

            if (favorite == null)
            {
                return NotFound("Favori kaydı bulunamadı.");
            }

            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();

            return Ok("Favorilerden kaldırıldı.");
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<Movie>>> GetUserFavorites(int userId)
        {
            var favorites = await _context.Favorites
                .Where(f => f.UserId == userId)
                .Join(
                    _context.Movies,
                    favorite => favorite.MovieId,
                    movie => movie.Id,
                    (favorite, movie) => movie
                )
                .OrderBy(m => m.Title)
                .ToListAsync();

            return Ok(favorites);
        }
    }
}