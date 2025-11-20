using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieBookingApi.Data;
using MovieBookingApi.Models;
using Microsoft.AspNetCore.Authorization;
namespace MovieBookingApi.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ShowtimesController : ControllerBase
{
    private readonly AppDbContext _db;

    public ShowtimesController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/showtimes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Showtime>>> GetShowtimes()
    {
        return await _db.Showtimes
                        .Include(s => s.Movie)
                        .Include(s => s.Screen)
                        .Include(s => s.Seats)
                        .ToListAsync();
    }

    // GET: api/showtimes/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Showtime>> GetShowtime(int id)
    {
        var showtime = await _db.Showtimes
                                .Include(s => s.Movie)
                                .Include(s => s.Screen)
                                .Include(s => s.Seats)
                                .FirstOrDefaultAsync(s => s.Id == id);

        if (showtime == null)
            return NotFound();

        return showtime;
    }

    // POST: api/showtimes
    [HttpPost]
    public async Task<ActionResult<Showtime>> CreateShowtime(Showtime showtime)
    {
        _db.Showtimes.Add(showtime);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetShowtime), new { id = showtime.Id }, showtime);
    }

    // PUT: api/showtimes/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateShowtime(int id, Showtime showtime)
    {
        if (id != showtime.Id)
            return BadRequest();

        _db.Entry(showtime).State = EntityState.Modified;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_db.Showtimes.Any(s => s.Id == id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }

    // DELETE: api/showtimes/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteShowtime(int id)
    {
        var showtime = await _db.Showtimes.FindAsync(id);
        if (showtime == null)
            return NotFound();

        _db.Showtimes.Remove(showtime);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
