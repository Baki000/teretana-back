using Microsoft.EntityFrameworkCore;
using Teretana.Application.Interfaces;
using Teretana.Domain.Models;
using Teretana.Infrastructure.Database;

namespace Teretana.Infrastructure.Repositories;

public class WorkoutRepository : IWorkoutRepository
{
    private readonly AppDbContext _context;

    public WorkoutRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Workout?> GetByIdAsync(int id)
    {
        return await _context.Workouts
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<IReadOnlyList<Workout>> GetByUserIdAsync(int userId)
    {
        return await _context.Workouts
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.WorkoutDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Workout>> GetByUserIdAndMonthAsync(
        int userId, int year, int month)
    {
        var start = new DateTime(year, month, 1);
        var end = start.AddMonths(1);

        return await _context.Workouts
            .Where(x =>
                x.UserId == userId
                && x.WorkoutDate >= start
                && x.WorkoutDate < end)
            .ToListAsync();
    }

    public async Task AddAsync(Workout workout)
    {
        await _context.Workouts.AddAsync(workout);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Workout workout)
    {
        _context.Workouts.Update(workout);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Workout workout)
    {
        _context.Workouts.Remove(workout);
        await _context.SaveChangesAsync();
    }
}
