using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieBookingApi.Data;
using MovieBookingApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace MovieBookingApi.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ScreensController : ControllerBase
{
    private readonly AppDbContext _db;

    public ScreensController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/screens
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Screen>>> GetScreens()
    {
        return await _db.Screens.Include(s => s.Showtimes).ToListAsync();
    }

    // GET: api/screens/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Screen>> GetScreen(int id)
    {
        var screen = await _db.Screens.Include(s => s.Showtimes)
                                      .FirstOrDefaultAsync(s => s.Id == id);

        if (screen == null)
            return NotFound();

        return screen;
    }

    // POST: api/screens
    [HttpPost]
    public async Task<ActionResult<Screen>> CreateScreen(Screen screen)
    {
        _db.Screens.Add(screen);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetScreen), new { id = screen.Id }, screen);
    }

    // PUT: api/screens/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateScreen(int id, Screen screen)
    {
        if (id != screen.Id)
            return BadRequest();

        _db.Entry(screen).State = EntityState.Modified;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_db.Screens.Any(s => s.Id == id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }

    // DELETE: api/screens/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteScreen(int id)
    {
        var screen = await _db.Screens.FindAsync(id);
        if (screen == null)
            return NotFound();

        _db.Screens.Remove(screen);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
