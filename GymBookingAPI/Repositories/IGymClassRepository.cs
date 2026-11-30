using GymBookingAPI.Models;

namespace GymBookingAPI.Repositories;

public interface IGymClassRepository
{
    Task<IEnumerable<GymClass>> GetAllAsync();
    Task<GymClass?> GetByIdAsync(int id);
    Task<bool> TrainerExistsAsync(int trainerId);
    Task AddAsync(GymClass gymClass);
    Task UpdateAsync(GymClass gymClass);
    Task DeleteAsync(GymClass gymClass);
}