using System.ComponentModel.DataAnnotations;

namespace GymBookingAPI.Dtos;

public record RegisterDto(
    [Required, StringLength(100)] string Name,
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Password);

public record LoginDto(
    [Required, EmailAddress] string Email,
    [Required] string Password);

// MemberId is null for the admin account
public record AuthResponseDto(string Token, DateTime ExpiresAt, string Email, IList<string> Roles, int? MemberId);