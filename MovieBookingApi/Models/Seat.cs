namespace MovieBookingApi.Models;

public class Seat
{
    public int Id{get; set;}
    public string SeatNumber {get; set;}=null!;
    public bool IsBooked{get; set;}= false;
    public int ShowtimeId {get; set;}
    public Showtime Showtime{get; set;}=null!;
    
}