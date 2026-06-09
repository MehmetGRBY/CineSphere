using CineSphere.Api.Data;
using CineSphere.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineSphere.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly CineSphereDbContext _context;

        public MoviesController(CineSphereDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Movie>>> GetMovies()
        {
            var movies = await _context.Movies
                .OrderBy(m => m.Id)
                .ToListAsync();

            return Ok(movies);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Movie>> GetMovieById(int id)
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            return Ok(movie);
        }
        [HttpGet("search")]
        public async Task<ActionResult<List<Movie>>> SearchMovies([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("Arama kelimesi boş olamaz.");
            }

            var movies = await _context.Movies
                .Where(m =>
                    m.Title.Contains(query) ||
                    (m.Genre != null && m.Genre.Contains(query)) ||
                    (m.Director != null && m.Director.Contains(query)))
                .OrderBy(m => m.Title)
                .ToListAsync();

            return Ok(movies);
        }

        [HttpGet("type/{type}")]
        public async Task<ActionResult<List<Movie>>> GetMoviesByType(string type)
        {
            if (type != "Movie" && type != "Series")
            {
                return BadRequest("Type sadece 'Movie' veya 'Series' olabilir.");
            }

            var movies = await _context.Movies
                .Where(m => m.Type == type)
                .OrderByDescending(m => m.ImdbRating)
                .ToListAsync();

            return Ok(movies);
        }

        [HttpGet("top-rated")]
        public async Task<ActionResult<List<Movie>>> GetTopRatedMovies()
        {
            var movies = await _context.Movies
                .Where(m => m.ImdbRating != null)
                .OrderByDescending(m => m.ImdbRating)
                .ThenBy(m => m.Title)
                .Take(10)
                .ToListAsync();

            return Ok(movies);
        }
    }
}