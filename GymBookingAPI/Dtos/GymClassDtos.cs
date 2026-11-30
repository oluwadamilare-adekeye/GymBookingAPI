using System.ComponentModel.DataAnnotations;

namespace GymBookingAPI.Dtos;

// Response: trainer name and spaces left instead of the raw Trainer/Bookings
public record GymClassDto(int Id, string Title, DateTime StartTime, int Capacity,
    int TrainerId, string TrainerName, int SpacesLeft);

// No Id on create/update - the database generates it
public record CreateGymClassDto(
    [Required, StringLength(100)] string Title,
    [Required] DateTime StartTime,
    [Range(1, 100)] int Capacity,
    [Range(1, int.MaxValue)] int TrainerId);

public record UpdateGymClassDto(
    [Required, StringLength(100)] string Title,
    [Required] DateTime StartTime,
    [Range(1, 100)] int Capacity,
    [Range(1, int.MaxValue)] int TrainerId);