using CineSphere.Api.Data;
using CineSphere.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineSphere.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecommendationsController : ControllerBase
    {
        private readonly CineSphereDbContext _context;

        public RecommendationsController(CineSphereDbContext context)
        {
            _context = context;
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<List<Movie>>> GetRecommendations(int userId)
        {
            var favoriteMovieIds = await _context.Favorites
                .Where(f => f.UserId == userId)
                .Select(f => f.MovieId)
                .ToListAsync();

            var watchedMovieIds = await _context.Watchlists
                .Where(w => w.UserId == userId && w.Status == "Watched")
                .Select(w => w.MovieId)
                .ToListAsync();

            var userMovieIds = favoriteMovieIds
                .Concat(watchedMovieIds)
                .Distinct()
                .ToList();

            if (!userMovieIds.Any())
            {
                var topRated = await _context.Movies
                    .Where(m => m.ImdbRating != null)
                    .OrderByDescending(m => m.ImdbRating)
                    .Take(10)
                    .ToListAsync();

                return Ok(topRated);
            }

            var genres = await _context.Movies
                .Where(m => userMovieIds.Contains(m.Id) && m.Genre != null)
                .Select(m => m.Genre!)
                .ToListAsync();

            var favoriteGenres = genres
                .SelectMany(g => g.Split(',', StringSplitOptions.RemoveEmptyEntries))
                .Select(g => g.Trim())
                .Where(g => !string.IsNullOrWhiteSpace(g))
                .GroupBy(g => g)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .Take(3)
                .ToList();

            if (!favoriteGenres.Any())
            {
                var topRated = await _context.Movies
                    .Where(m => m.ImdbRating != null && !userMovieIds.Contains(m.Id))
                    .OrderByDescending(m => m.ImdbRating)
                    .Take(10)
                    .ToListAsync();

                return Ok(topRated);
            }

            var recommendations = await _context.Movies
                .Where(m =>
                    m.ImdbRating != null &&
                    m.Genre != null &&
                    !userMovieIds.Contains(m.Id) &&
                    favoriteGenres.Any(g => m.Genre.Contains(g)))
                .OrderByDescending(m => m.ImdbRating)
                .ThenBy(m => m.Title)
                .Take(10)
                .ToListAsync();

            return Ok(recommendations);
        }
    }
}