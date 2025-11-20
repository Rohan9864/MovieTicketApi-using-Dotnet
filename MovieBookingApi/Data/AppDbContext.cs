using Microsoft.EntityFrameworkCore;
using MovieBookingApi.Models;

namespace MovieBookingApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Movie> Movies { get; set; } = null!;
    public DbSet<Screen> Screens { get; set; } = null!;
    public DbSet<Showtime> Showtimes { get; set; } = null!;
    public DbSet<Seat> Seats { get; set; } = null!;
    public DbSet<Booking> Bookings { get; set; } = null!;
}
