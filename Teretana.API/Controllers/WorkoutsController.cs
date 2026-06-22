using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Teretana.API.Extensions;
using Teretana.Application.DTO;
using Teretana.Application.Interfaces;

namespace Teretana.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WorkoutsController : ControllerBase
{
    private readonly IWorkoutService _workoutService;

    public WorkoutsController(IWorkoutService workoutService)
    {
        _workoutService = workoutService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = User.GetUserId();
        var workouts = await _workoutService.GetAllAsync(userId);

        return Ok(workouts);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = User.GetUserId();
        var workout = await _workoutService.GetByIdAsync(userId, id);

        return Ok(workout);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateWorkoutDto request)
    {
        var userId = User.GetUserId();
        var workout = await _workoutService.CreateAsync(userId, request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = workout.Id },
            workout);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, CreateWorkoutDto request)
    {
        var userId = User.GetUserId();
        var workout = await _workoutService.UpdateAsync(
            userId, id, request);

        return Ok(workout);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.GetUserId();
        await _workoutService.DeleteAsync(userId, id);

        return NoContent();
    }
}
