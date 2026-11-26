namespace GymBookingAPI.Models;

public class GymClass
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public int Capacity { get; set; }

    // Foreign key + navigation back to the trainer
    public int TrainerId { get; set; }
    public Trainer Trainer { get; set; } = null!;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}