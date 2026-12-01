using System.ComponentModel.DataAnnotations;

namespace GymBookingAPI.Dtos;

public record BookingDto(int Id, int MemberId, string MemberName,
    int GymClassId, string ClassTitle, DateTime ClassStartTime, DateTime BookedAt);

public record CreateBookingDto(
    [Range(1, int.MaxValue)] int MemberId,
    [Range(1, int.MaxValue)] int GymClassId);

// Updating a booking = moving it to a different class
public record UpdateBookingDto(
    [Range(1, int.MaxValue)] int GymClassId);