using System.ComponentModel.DataAnnotations;

namespace GymBookingAPI.Dtos;

// What the client receives (no navigation collections, adds a computed ClassCount)
public record TrainerDto(int Id, string Name, string Email, string Speciality, int ClassCount);

// What the client sends to create a trainer (no Id, the database assigns it)
public record CreateTrainerDto(
    [Required, StringLength(100)] string Name,
    [Required, EmailAddress] string Email,
    [Required, StringLength(50)] string Speciality);

public record UpdateTrainerDto(
    [Required, StringLength(100)] string Name,
    [Required, EmailAddress] string Email,
    [Required, StringLength(50)] string Speciality);