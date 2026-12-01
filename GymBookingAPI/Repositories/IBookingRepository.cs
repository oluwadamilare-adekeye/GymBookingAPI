using GymBookingAPI.Models;

namespace GymBookingAPI.Repositories;

public interface IBookingRepository
{
    Task<IEnumerable<Booking>> GetAllAsync();
    Task<Booking?> GetByIdAsync(int id);
    Task<GymClass?> GetClassWithBookingsAsync(int classId);
    Task<bool> MemberExistsAsync(int memberId);
    Task<bool> AlreadyBookedAsync(int memberId, int classId, int? excludeBookingId = null);
    Task AddAsync(Booking booking);
    Task UpdateAsync(Booking booking);
    Task DeleteAsync(Booking booking);
}