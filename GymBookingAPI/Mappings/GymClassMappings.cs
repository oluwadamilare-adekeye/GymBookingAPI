using GymBookingAPI.Dtos;
using GymBookingAPI.Models;

namespace GymBookingAPI.Mappings;

public static class GymClassMappings
{
    // Needs Trainer and Bookings loaded with .Include()
    public static GymClassDto ToDto(this GymClass c) =>
        new(c.Id, c.Title, c.StartTime, c.Capacity, c.TrainerId,
            c.Trainer.Name, c.Capacity - c.Bookings.Count);

    public static GymClass ToEntity(this CreateGymClassDto dto) => new()
    {
        Title = dto.Title,
        StartTime = dto.StartTime,
        Capacity = dto.Capacity,
        TrainerId = dto.TrainerId
    };

    public static void ApplyTo(this UpdateGymClassDto dto, GymClass c)
    {
        c.Title = dto.Title;
        c.StartTime = dto.StartTime;
        c.Capacity = dto.Capacity;
        c.TrainerId = dto.TrainerId;
    }
}