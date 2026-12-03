using GymBookingAPI.Data;
using GymBookingAPI.Dtos;
using GymBookingAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GymBookingAPI.Repositories;

public class GymClassRepository(GymContext context) : IGymClassRepository
{
    public async Task<(IEnumerable<GymClass> Items, int TotalCount)> GetPagedAsync(GymClassQuery query)
    {
        var classes = context.GymClasses
            .Include(c => c.Trainer)
            .Include(c => c.Bookings)
            .AsQueryable();

        // Filters are only applied when provided, and run in the database (IQueryable)
        if (query.TrainerId is not null)
            classes = classes.Where(c => c.TrainerId == query.TrainerId);
        if (query.From is not null)
            classes = classes.Where(c => c.StartTime >= query.From);
        if (query.To is not null)
            classes = classes.Where(c => c.StartTime <= query.To);
        if (!string.IsNullOrWhiteSpace(query.Search))
            classes = classes.Where(c => EF.Functions.Like(c.Title, $"%{query.Search}%"));

        var total = await classes.CountAsync();

        var items = await classes
            .OrderBy(c => c.StartTime)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return (items, total);
    }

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