using Teretana.Application.DTO;
using Teretana.Application.Exceptions;
using Teretana.Application.Interfaces;

namespace Teretana.Application.Services;

public class ProgressService : IProgressService
{
    private readonly IWorkoutRepository _workoutRepository;

    public ProgressService(IWorkoutRepository workoutRepository)
    {
        _workoutRepository = workoutRepository;
    }

    public async Task<MonthlyProgressDto> GetMonthlyProgressAsync(
        int userId, int year, int month)
    {
        if (month is < 1 or > 12)
        {
            throw new AppException("Month must be between 1 and 12");
        }

        if (year < 2000 || year > 2100)
        {
            throw new AppException("Year is out of valid range");
        }

        var workouts = await _workoutRepository
            .GetByUserIdAndMonthAsync(userId, year, month);

        var daysInMonth = DateTime.DaysInMonth(year, month);
        var weekCount = (int)Math.Ceiling(daysInMonth / 7.0);

        var weeks = new List<WeeklyProgressDto>();

        for (var week = 1; week <= weekCount; week++)
        {
            var weekStartDay = (week - 1) * 7 + 1;
            var weekEndDay = Math.Min(week * 7, daysInMonth);

            var weekStart = new DateTime(year, month, weekStartDay);
            var weekEnd = new DateTime(year, month, weekEndDay, 23, 59, 59);

            var weekWorkouts = workouts
                .Where(w =>
                    w.WorkoutDate >= weekStart
                    && w.WorkoutDate <= weekEnd)
                .ToList();

            weeks.Add(new WeeklyProgressDto
            {
                WeekNumber = week,
                TotalDuration = weekWorkouts.Sum(w => w.Duration),
                WorkoutCount = weekWorkouts.Count,
                AverageDifficulty = weekWorkouts.Count == 0
                    ? 0
                    : weekWorkouts.Average(w => w.Difficulty),
                AverageFatigue = weekWorkouts.Count == 0
                    ? 0
                    : weekWorkouts.Average(w => w.Fatigue)
            });
        }

        return new MonthlyProgressDto
        {
            Year = year,
            Month = month,
            Weeks = weeks
        };
    }
}
