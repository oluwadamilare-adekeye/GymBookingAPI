using GymBookingAPI.Dtos;
using GymBookingAPI.Models;

namespace GymBookingAPI.Mappings;

public static class MemberMappings
{
    public static MemberDto ToDto(this Member m) =>
        new(m.Id, m.Name, m.Email, m.JoinDate, m.Bookings.Count);

    public static Member ToEntity(this CreateMemberDto dto) => new()
    {
        Name = dto.Name,
        Email = dto.Email,
        JoinDate = DateTime.UtcNow
    };

    public static void ApplyTo(this UpdateMemberDto dto, Member m)
    {
        m.Name = dto.Name;
        m.Email = dto.Email;
    }
}