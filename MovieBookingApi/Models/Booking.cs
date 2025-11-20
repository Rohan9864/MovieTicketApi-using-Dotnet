using System;
using System.Collections.Generic;

namespace MovieBookingApi.Models;
public class Booking
{
   public int Id{get; set;}
   public int UserId{get; set;}
   public User User{get; set;}=null!;
   public int ShowtimeId{get; set; }
   public Showtime Showtime{get; set;}=null!;
   public List<string>Seats{get; set;}=new();
   public DateTime BookingTime{get; set;}=DateTime.Now;
   

}