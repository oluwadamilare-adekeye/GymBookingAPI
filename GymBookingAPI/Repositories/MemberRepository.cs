using GymBookingAPI.Data;
using GymBookingAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GymBookingAPI.Repositories;

public class MemberRepository(GymContext context) : IMemberRepository
{
    public async Task<IEnumerable<Member>> GetAllAsync() =>
        await context.Members.Include(m => m.Bookings).ToListAsync();

    public async Task<Member?> GetByIdAsync(int id) =>
        await context.Members.Include(m => m.Bookings).FirstOrDefaultAsync(m => m.Id == id);

    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null) =>
        await context.Members.AnyAsync(m => m.Email == email && m.Id != excludeId);

    public async Task AddAsync(Member member)
    {
        context.Members.Add(member);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Member member)
    {
        context.Members.Update(member);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Member member)
    {
        context.Members.Remove(member);
        await context.SaveChangesAsync();
    }
    
    public async Task<Member?> GetByUserIdAsync(string userId) =>
        await context.Members.FirstOrDefaultAsync(m => m.UserId == userId);
}