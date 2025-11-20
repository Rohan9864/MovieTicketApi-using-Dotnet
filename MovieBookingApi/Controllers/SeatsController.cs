using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieBookingApi.Data;
using MovieBookingApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace MovieBookingApi.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SeatsController : ControllerBase
{
    private readonly AppDbContext _db;

    public SeatsController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/seats
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Seat>>> GetSeats()
    {
        return await _db.Seats
                        .Include(s => s.Showtime)
                        .ToListAsync();
    }

    // GET: api/seats/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Seat>> GetSeat(int id)
    {
        var seat = await _db.Seats
                            .Include(s => s.Showtime)
                            .FirstOrDefaultAsync(s => s.Id == id);

        if (seat == null)
            return NotFound();

        return seat;
    }

    // POST: api/seats
    [HttpPost]
    public async Task<ActionResult<Seat>> CreateSeat(Seat seat)
    {
        _db.Seats.Add(seat);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetSeat), new { id = seat.Id }, seat);
    }

    // PUT: api/seats/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSeat(int id, Seat seat)
    {
        if (id != seat.Id)
            return BadRequest();

        _db.Entry(seat).State = EntityState.Modified;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_db.Seats.Any(s => s.Id == id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }

    // DELETE: api/seats/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSeat(int id)
    {
        var seat = await _db.Seats.FindAsync(id);
        if (seat == null)
            return NotFound();

        _db.Seats.Remove(seat);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
