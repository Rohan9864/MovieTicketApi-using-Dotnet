using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieBookingApi.Data;
using MovieBookingApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace MovieBookingApi.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _db;

    public BookingsController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/bookings
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Booking>>> GetBookings()
    {
        return await _db.Bookings
                        .Include(b => b.User)
                        .Include(b => b.Showtime)
                        .ToListAsync();
    }

    // GET: api/bookings/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Booking>> GetBooking(int id)
    {
        var booking = await _db.Bookings
                               .Include(b => b.User)
                               .Include(b => b.Showtime)
                               .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
            return NotFound();

        return booking;
    }

    // POST: api/bookings
    [HttpPost]
    public async Task<ActionResult<Booking>> CreateBooking(Booking booking)
    {
        // Optional: validate that seats are available
        var showtimeSeats = await _db.Seats
                                     .Where(s => s.ShowtimeId == booking.ShowtimeId)
                                     .ToListAsync();

        foreach (var seatNumber in booking.Seats)
        {
            var seat = showtimeSeats.FirstOrDefault(s => s.SeatNumber == seatNumber);
            if (seat == null || seat.IsBooked)
                return BadRequest($"Seat {seatNumber} is not available.");

            seat.IsBooked = true; // mark seat as booked
        }

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, booking);
    }

    // PUT: api/bookings/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBooking(int id, Booking booking)
    {
        if (id != booking.Id)
            return BadRequest();

        _db.Entry(booking).State = EntityState.Modified;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_db.Bookings.Any(b => b.Id == id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }

    // DELETE: api/bookings/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        var booking = await _db.Bookings.FindAsync(id);
        if (booking == null)
            return NotFound();

        // Optional: unbook seats when deleting
        var showtimeSeats = await _db.Seats
                                     .Where(s => s.ShowtimeId == booking.ShowtimeId && booking.Seats.Contains(s.SeatNumber))
                                     .ToListAsync();

        foreach (var seat in showtimeSeats)
        {
            seat.IsBooked = false;
        }

        _db.Bookings.Remove(booking);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
