namespace GymBookingAPI.Models;

public class Member
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime JoinDate { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}