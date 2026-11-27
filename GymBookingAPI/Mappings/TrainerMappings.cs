using GymBookingAPI.Dtos;
using GymBookingAPI.Models;

namespace GymBookingAPI.Mappings;

public static class TrainerMappings
{
    public static TrainerDto ToDto(this Trainer t) =>
        new(t.Id, t.Name, t.Email, t.Speciality, t.Classes.Count);

    public static Trainer ToEntity(this CreateTrainerDto dto) => new()
    {
        Name = dto.Name,
        Email = dto.Email,
        Speciality = dto.Speciality
    };

    public static void ApplyTo(this UpdateTrainerDto dto, Trainer t)
    {
        t.Name = dto.Name;
        t.Email = dto.Email;
        t.Speciality = dto.Speciality;
    }
}