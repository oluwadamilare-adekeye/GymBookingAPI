using GymBookingAPI.Data;
using GymBookingAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GymBookingAPI.Repositories;

public class BookingRepository(GymContext context) : IBookingRepository
{
    public async Task<IEnumerable<Booking>> GetAllAsync() =>
        await context.Bookings
            .Include(b => b.Member)
            .Include(b => b.GymClass)
            .ToListAsync();

    public async Task<Booking?> GetByIdAsync(int id) =>
        await context.Bookings
            .Include(b => b.Member)
            .Include(b => b.GymClass)
            .FirstOrDefaultAsync(b => b.Id == id);

    // Loads the class with its bookings so we can check capacity
    public async Task<GymClass?> GetClassWithBookingsAsync(int classId) =>
        await context.GymClasses
            .Include(c => c.Bookings)
            .FirstOrDefaultAsync(c => c.Id == classId);

    public async Task<bool> MemberExistsAsync(int memberId) =>
        await context.Members.AnyAsync(m => m.Id == memberId);

    public async Task<bool> AlreadyBookedAsync(int memberId, int classId, int? excludeBookingId = null) =>
        await context.Bookings.AnyAsync(b =>
            b.MemberId == memberId && b.GymClassId == classId && b.Id != excludeBookingId);

    public async Task AddAsync(Booking booking)
    {
        context.Bookings.Add(booking);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Booking booking)
    {
        context.Bookings.Update(booking);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Booking booking)
    {
        context.Bookings.Remove(booking);
        await context.SaveChangesAsync();
    }
}