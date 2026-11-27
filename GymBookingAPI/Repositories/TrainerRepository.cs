using GymBookingAPI.Data;
using GymBookingAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GymBookingAPI.Repositories;

public class TrainerRepository(GymContext context) : ITrainerRepository
{
    public async Task<IEnumerable<Trainer>> GetAllAsync() =>
        await context.Trainers.Include(t => t.Classes).ToListAsync();

    public async Task<Trainer?> GetByIdAsync(int id) =>
        await context.Trainers.Include(t => t.Classes).FirstOrDefaultAsync(t => t.Id == id);

    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null) =>
        await context.Trainers.AnyAsync(t => t.Email == email && t.Id != excludeId);

    public async Task<bool> HasClassesAsync(int id) =>
        await context.GymClasses.AnyAsync(c => c.TrainerId == id);

    public async Task AddAsync(Trainer trainer)
    {
        context.Trainers.Add(trainer);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Trainer trainer)
    {
        context.Trainers.Update(trainer);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Trainer trainer)
    {
        context.Trainers.Remove(trainer);
        await context.SaveChangesAsync();
    }
}