using GymBookingAPI.Dtos;
using GymBookingAPI.Models;

namespace GymBookingAPI.Mappings;

public static class BookingMappings
{
    // Needs Member and GymClass loaded with .Include()
    public static BookingDto ToDto(this Booking b) =>
        new(b.Id, b.MemberId, b.Member.Name,
            b.GymClassId, b.GymClass.Title, b.GymClass.StartTime, b.BookedAt);
}