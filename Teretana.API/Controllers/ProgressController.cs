using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Teretana.API.Extensions;
using Teretana.Application.Interfaces;

namespace Teretana.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProgressController : ControllerBase
{
    private readonly IProgressService _progressService;

    public ProgressController(IProgressService progressService)
    {
        _progressService = progressService;
    }

    [HttpGet("monthly")]
    public async Task<IActionResult> GetMonthly(
        [FromQuery] int year,
        [FromQuery] int month)
    {
        var userId = User.GetUserId();
        var progress = await _progressService
            .GetMonthlyProgressAsync(userId, year, month);

        return Ok(progress);
    }
}
