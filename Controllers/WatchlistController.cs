using FilmLogAPI.Data;
using FilmLogAPI.DTOs;
using FilmLogAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FilmLogAPI.Controllers
{
    [Authorize] // 1. This locks down the ENTIRE controller. No Token = No Access.
    [Route("api/[controller]")]
    [ApiController]
    public class WatchlistController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WatchlistController(AppDbContext context)
        {
            _context = context;
        }

        // Helper method to securely get the logged-in User's ID from their Token
        private int GetUserId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.Parse(userIdString!);
        }

        // GET: /api/watchlist
        [HttpGet]
        public async Task<IActionResult> GetWatchlist()
        {
            var userId = GetUserId();
            var watchlist = await _context.Watchlist
                                          .Where(w => w.UserId == userId)
                                          .ToListAsync();
            return Ok(watchlist);
        }

        // POST: /api/watchlist
        [HttpPost]
        public async Task<IActionResult> AddToWatchlist(MovieDto request)
        {
            var userId = GetUserId();

            // Prevent adding duplicates
            if (await _context.Watchlist.AnyAsync(w => w.UserId == userId && w.Title == request.Title))
                return BadRequest("Movie is already in your watchlist.");

            var newWatchlistItem = new WatchlistItem
            {
                UserId = userId,
                Title = request.Title,
                Year = request.Year,
                Poster = request.Poster,
                Actors = request.Actors,
                Genre = request.Genre
            };

            _context.Watchlist.Add(newWatchlistItem);
            await _context.SaveChangesAsync();

            return Ok(newWatchlistItem);
        }

        // DELETE: /api/watchlist/{title}
        [HttpDelete("{title}")]
        public async Task<IActionResult> RemoveFromWatchlist(string title)
        {
            var userId = GetUserId();

            // Find the specific movie for this specific user
            var movie = await _context.Watchlist
                                      .FirstOrDefaultAsync(w => w.UserId == userId && w.Title == title);

            if (movie == null)
                return NotFound("Movie not found in watchlist.");

            _context.Watchlist.Remove(movie);
            await _context.SaveChangesAsync();

            return Ok("Movie removed from watchlist.");
        }
    }
}