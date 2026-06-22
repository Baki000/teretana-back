using Teretana.Application.DTO;
using Teretana.Application.Exceptions;
using Teretana.Application.Interfaces;
using Teretana.Domain.Enums;
using Teretana.Domain.Models;

namespace Teretana.Application.Services;

public class WorkoutService : IWorkoutService
{
    private readonly IWorkoutRepository _workoutRepository;

    public WorkoutService(IWorkoutRepository workoutRepository)
    {
        _workoutRepository = workoutRepository;
    }

    public async Task<WorkoutDto> CreateAsync(
        int userId, CreateWorkoutDto request)
    {
        ValidateWorkout(request);

        var workout = new Workout
        {
            UserId = userId,
            ExerciseType = request.ExerciseType,
            Duration = request.Duration,
            CaloriesBurned = request.CaloriesBurned,
            Difficulty = request.Difficulty,
            Fatigue = request.Fatigue,
            Notes = request.Notes,
            WorkoutDate = request.WorkoutDate
        };

        await _workoutRepository.AddAsync(workout);

        return MapToDto(workout);
    }

    public async Task<IReadOnlyList<WorkoutDto>> GetAllAsync(int userId)
    {
        var workouts = await _workoutRepository.GetByUserIdAsync(userId);

        return workouts.Select(MapToDto).ToList();
    }

    public async Task<WorkoutDto> GetByIdAsync(int userId, int workoutId)
    {
        var workout = await GetOwnedWorkoutAsync(userId, workoutId);

        return MapToDto(workout);
    }

    public async Task<WorkoutDto> UpdateAsync(
        int userId, int workoutId, CreateWorkoutDto request)
    {
        ValidateWorkout(request);

        var workout = await GetOwnedWorkoutAsync(userId, workoutId);

        workout.ExerciseType = request.ExerciseType;
        workout.Duration = request.Duration;
        workout.CaloriesBurned = request.CaloriesBurned;
        workout.Difficulty = request.Difficulty;
        workout.Fatigue = request.Fatigue;
        workout.Notes = request.Notes;
        workout.WorkoutDate = request.WorkoutDate;

        await _workoutRepository.UpdateAsync(workout);

        return MapToDto(workout);
    }

    public async Task DeleteAsync(int userId, int workoutId)
    {
        var workout = await GetOwnedWorkoutAsync(userId, workoutId);

        await _workoutRepository.DeleteAsync(workout);
    }

    private async Task<Workout> GetOwnedWorkoutAsync(int userId, int workoutId)
    {
        var workout = await _workoutRepository.GetByIdAsync(workoutId);

        if (workout == null || workout.UserId != userId)
        {
            throw new AppException("Workout not found", 404);
        }

        return workout;
    }

    private static void ValidateWorkout(CreateWorkoutDto request)
    {
        if (!Enum.IsDefined(typeof(ExerciseType), request.ExerciseType))
        {
            throw new AppException("Invalid exercise type");
        }

        if (request.Duration <= 0)
        {
            throw new AppException("Duration must be greater than zero");
        }

        if (request.CaloriesBurned < 0)
        {
            throw new AppException("Calories burned cannot be negative");
        }

        if (request.Difficulty is < 1 or > 10)
        {
            throw new AppException("Difficulty must be between 1 and 10");
        }

        if (request.Fatigue is < 1 or > 10)
        {
            throw new AppException("Fatigue must be between 1 and 10");
        }
    }

    private static WorkoutDto MapToDto(Workout workout)
    {
        return new WorkoutDto
        {
            Id = workout.Id,
            ExerciseType = workout.ExerciseType,
            Duration = workout.Duration,
            CaloriesBurned = workout.CaloriesBurned,
            Difficulty = workout.Difficulty,
            Fatigue = workout.Fatigue,
            Notes = workout.Notes,
            WorkoutDate = workout.WorkoutDate
        };
    }
}
