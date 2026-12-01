using System.ComponentModel.DataAnnotations;

namespace GymBookingAPI.Dtos;

public record MemberDto(int Id, string Name, string Email, DateTime JoinDate, int BookingCount);

// JoinDate isn't sent by the client - the server sets it on create
public record CreateMemberDto(
    [Required, StringLength(100)] string Name,
    [Required, EmailAddress] string Email);

public record UpdateMemberDto(
    [Required, StringLength(100)] string Name,
    [Required, EmailAddress] string Email);