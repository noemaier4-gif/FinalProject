using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisionLearn.Server.DTOs;
using VisionLearn.Server.Services;

namespace VisionLearn.Server.Controllers;

[ApiController]
[Authorize]
[Route("api/stats")]
public class StatsController : ControllerBase
{
    private readonly IScanService _scans;

    public StatsController(IScanService scans)
    {
        _scans = scans;
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserStatsDto>> GetMyStats()
    {
        return Ok(await _scans.GetStatsAsync(User.GetUserId()));
    }
}
