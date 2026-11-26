namespace GymBookingAPI.Models;

public class Trainer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Speciality { get; set; } = string.Empty;

    // One trainer -> many classes (the one-to-many relationship)
    public ICollection<GymClass> Classes { get; set; } = new List<GymClass>();
}