using Teretana.Application.DTO;

namespace Teretana.Application.Interfaces;

public interface IWorkoutService
{
    Task<WorkoutDto> CreateAsync(int userId, CreateWorkoutDto request);

    Task<IReadOnlyList<WorkoutDto>> GetAllAsync(int userId);

    Task<WorkoutDto> GetByIdAsync(int userId, int workoutId);

    Task<WorkoutDto> UpdateAsync(
        int userId, int workoutId, CreateWorkoutDto request);

    Task DeleteAsync(int userId, int workoutId);
}
