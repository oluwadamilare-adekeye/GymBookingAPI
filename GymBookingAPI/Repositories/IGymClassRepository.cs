using GymBookingAPI.Models;
using GymBookingAPI.Dtos;

namespace GymBookingAPI.Repositories;

public interface IGymClassRepository
{
    Task<(IEnumerable<GymClass> Items, int TotalCount)> GetPagedAsync(GymClassQuery query);
    Task<GymClass?> GetByIdAsync(int id);
    Task<bool> TrainerExistsAsync(int trainerId);
    Task AddAsync(GymClass gymClass);
    Task UpdateAsync(GymClass gymClass);
    Task DeleteAsync(GymClass gymClass);
}