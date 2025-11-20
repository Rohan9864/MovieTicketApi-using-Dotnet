using System;
using System.Collections.Generic;

namespace MovieBookingApi.Models;
public class Showtime
{
    public int Id {get; set;}
    public int MovieId{get; set; }
    public Movie Movie{get; set;}=null!;
    public int ScreenId{get; set;}
    public Screen Screen{get; set;}=null!;
    public DateTime StartTime {get; set;}
    public ICollection<Seat>? Seats{get; set;}=new List<Seat>();
    public ICollection<Booking>? Bookings{get; set;}=new List<Booking>();






}