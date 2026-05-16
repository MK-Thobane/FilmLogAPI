using FilmLogAPI.Data;
using FilmLogAPI.DTOs;
using FilmLogAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FilmLogAPI.Controllers
{
    [Authorize] 
    [Route("api/[controller]")]
    [ApiController]
    public class WatchedController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WatchedController(AppDbContext context)
        {
            _context = context;
        }

        private int GetUserId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.Parse(userIdString!);
        }

        // GET: /api/watched
        [HttpGet]
        public async Task<IActionResult> GetWatchedList()
        {
            var userId = GetUserId();
            var watchedList = await _context.WatchedList
                                          .Where(w => w.UserId == userId)
                                          .ToListAsync();
            return Ok(watchedList);
        }

        // POST: /api/watched
        [HttpPost]
        public async Task<IActionResult> AddToWatched(MovieDto request)
        {
            var userId = GetUserId();

            // Checks if user has already watched the movie
            var existingMovie = await _context.WatchedList
                                              .FirstOrDefaultAsync(w => w.UserId == userId && w.Title == request.Title);

            if (existingMovie != null)
            {
                // If it exist
                existingMovie.TimesWatched += 1;
                await _context.SaveChangesAsync();
                return Ok(existingMovie);
            }

            // If does not exist
            var newWatchedItem = new WatchedItem
            {
                UserId = userId,
                Title = request.Title,
                Year = request.Year,
                Poster = request.Poster,
                Actors = request.Actors,
                Genre = request.Genre,
                TimesWatched = 1
            };

            _context.WatchedList.Add(newWatchedItem);
            await _context.SaveChangesAsync();

            return Ok(newWatchedItem);
        }

        // POST: /api/watched/reset/{id}
        [HttpPost("reset/{id}")]
        public async Task<IActionResult> ResetCounter(int id)
        {
            var userId = GetUserId();

            // Find movie by ID
            var movie = await _context.WatchedList
                                      .FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);

            if (movie == null)
                return NotFound("Movie not found in watched list.");

            // Reset the count to 0
            movie.TimesWatched = 0;
            await _context.SaveChangesAsync();

            return Ok(movie);
        }

        // DELETE: /api/watched/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveFromWatched(int id)
        {
            var userId = GetUserId();
            var movie = await _context.WatchedList
                                      .FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);

            if (movie == null)
                return NotFound("Movie not found.");

            _context.WatchedList.Remove(movie);
            await _context.SaveChangesAsync();

            return Ok("Movie completely removed from history.");
        }
    }
}