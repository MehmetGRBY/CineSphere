using CineSphere.Api.Data;
using CineSphere.Api.DTOs;
using CineSphere.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineSphere.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WatchlistsController : ControllerBase
    {
        private readonly CineSphereDbContext _context;

        public WatchlistsController(CineSphereDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult> AddToWatchlist(CreateWatchlistDto request)
        {
            if (!IsValidStatus(request.Status))
            {
                return BadRequest("Status sadece 'WantToWatch' veya 'Watched' olabilir.");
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

            var existing = await _context.Watchlists
                .FirstOrDefaultAsync(w => w.UserId == request.UserId && w.MovieId == request.MovieId);

            if (existing != null)
            {
                existing.Status = request.Status;
                await _context.SaveChangesAsync();

                return Ok("İzleme durumu güncellendi.");
            }

            var watchlist = new Watchlist
            {
                UserId = request.UserId,
                MovieId = request.MovieId,
                Status = request.Status,
                CreatedAt = DateTime.Now
            };

            _context.Watchlists.Add(watchlist);
            await _context.SaveChangesAsync();

            return Ok("İzleme listesine eklendi.");
        }

        [HttpPut]
        public async Task<ActionResult> UpdateWatchlist(UpdateWatchlistDto request)
        {
            if (!IsValidStatus(request.Status))
            {
                return BadRequest("Status sadece 'WantToWatch' veya 'Watched' olabilir.");
            }

            var watchlist = await _context.Watchlists
                .FirstOrDefaultAsync(w => w.UserId == request.UserId && w.MovieId == request.MovieId);

            if (watchlist == null)
            {
                return NotFound("İzleme listesi kaydı bulunamadı.");
            }

            watchlist.Status = request.Status;
            await _context.SaveChangesAsync();

            return Ok("İzleme durumu güncellendi.");
        }

        [HttpDelete]
        public async Task<ActionResult> RemoveFromWatchlist(CreateWatchlistDto request)
        {
            var watchlist = await _context.Watchlists
                .FirstOrDefaultAsync(w => w.UserId == request.UserId && w.MovieId == request.MovieId);

            if (watchlist == null)
            {
                return NotFound("İzleme listesi kaydı bulunamadı.");
            }

            _context.Watchlists.Remove(watchlist);
            await _context.SaveChangesAsync();

            return Ok("İzleme listesinden kaldırıldı.");
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<Movie>>> GetUserWatchlist(int userId)
        {
            var movies = await _context.Watchlists
                .Where(w => w.UserId == userId)
                .Join(
                    _context.Movies,
                    watchlist => watchlist.MovieId,
                    movie => movie.Id,
                    (watchlist, movie) => movie
                )
                .OrderBy(m => m.Title)
                .ToListAsync();

            return Ok(movies);
        }

        [HttpGet("user/{userId}/status/{status}")]
        public async Task<ActionResult<List<Movie>>> GetUserWatchlistByStatus(int userId, string status)
        {
            if (!IsValidStatus(status))
            {
                return BadRequest("Status sadece 'WantToWatch' veya 'Watched' olabilir.");
            }

            var movies = await _context.Watchlists
                .Where(w => w.UserId == userId && w.Status == status)
                .Join(
                    _context.Movies,
                    watchlist => watchlist.MovieId,
                    movie => movie.Id,
                    (watchlist, movie) => movie
                )
                .OrderBy(m => m.Title)
                .ToListAsync();

            return Ok(movies);
        }

        private static bool IsValidStatus(string status)
        {
            return status == "WantToWatch" || status == "Watched";
        }
    }
}