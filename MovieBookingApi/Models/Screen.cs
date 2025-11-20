using System.Collections.Generic;
namespace MovieBookingApi.Models;

public class Screen
{
    public int Id{get; set;}
    public string Name{get; set; }=null!;
    public int TotalSeats {get; set;}
    public ICollection<Showtime>? Showtimes {get; set;}=new List<Showtime>();

}