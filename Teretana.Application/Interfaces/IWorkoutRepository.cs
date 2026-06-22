using Teretana.Domain.Models;

namespace Teretana.Application.Interfaces;

public interface IWorkoutRepository
{
    Task<Workout?> GetByIdAsync(int id);

    Task<IReadOnlyList<Workout>> GetByUserIdAsync(int userId);

    Task<IReadOnlyList<Workout>> GetByUserIdAndMonthAsync(
        int userId, int year, int month);

    Task AddAsync(Workout workout);

    Task UpdateAsync(Workout workout);

    Task DeleteAsync(Workout workout);
}
