using System.Text.Json.Serialization;

namespace MovieBookingApi.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;

    [JsonIgnore]
    public ICollection<Booking>? Bookings { get; set; } = new List<Booking>();
}
