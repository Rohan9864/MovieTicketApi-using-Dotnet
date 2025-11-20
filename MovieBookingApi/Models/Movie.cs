using System.Collections.Generic;

namespace MovieBookingApi.Models;
public class Movie
{
    public int Id {get; set ;}

    public  string Title {get; set;}=null!;

    public String Description {get; set;}=null!;
    public ICollection<Showtime>? Showtimes { get; set; }= new List<Showtime>();
}