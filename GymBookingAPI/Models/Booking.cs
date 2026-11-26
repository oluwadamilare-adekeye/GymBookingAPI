namespace GymBookingAPI.Models;

public class Booking
{
    public int Id { get; set; }
    public DateTime BookedAt { get; set; }

    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;

    public int GymClassId { get; set; }
    public GymClass GymClass { get; set; } = null!;
}