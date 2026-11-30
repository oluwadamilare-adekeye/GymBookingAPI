using GymBookingAPI.Data;
using GymBookingAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GymBookingAPI.Repositories;

public class GymClassRepository(GymContext context) : IGymClassRepository
{
    public async Task<IEnumerable<GymClass>> GetAllAsync() =>
        await context.GymClasses
            .Include(c => c.Trainer)
            .Include(c => c.Bookings)
            .OrderBy(c => c.StartTime)
            .ToListAsync();

    public async Task<GymClass?> GetByIdAsync(int id) =>
        await context.GymClasses
            .Include(c => c.Trainer)
            .Include(c => c.Bookings)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<bool> TrainerExistsAsync(int trainerId) =>
        await context.Trainers.AnyAsync(t => t.Id == trainerId);

    public async Task AddAsync(GymClass gymClass)
    {
        context.GymClasses.Add(gymClass);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(GymClass gymClass)
    {
        context.GymClasses.Update(gymClass);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(GymClass gymClass)
    {
        context.GymClasses.Remove(gymClass);
        await context.SaveChangesAsync();
    }
}