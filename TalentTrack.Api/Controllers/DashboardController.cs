using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalentTrack.Application.Interfaces;

namespace TalentTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "CEO,Admin")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(
        IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> Summary()
    {
        var result =
            await _dashboardService.GetSummaryAsync();

        return Ok(result);
    }

    [HttpGet("department-stats")]
    public async Task<IActionResult> DepartmentStats()
    {
        var result =
            await _dashboardService
                .GetDepartmentStatsAsync();

        return Ok(result);
    }

    [HttpGet("mentor-stats")]
    public async Task<IActionResult> MentorStats()
    {
        var result =
            await _dashboardService
                .GetMentorStatsAsync();

        return Ok(result);
    }

    [HttpGet("recent-placements")]
    public async Task<IActionResult> RecentPlacements()
    {
        var result =
            await _dashboardService
                .GetRecentPlacementsAsync();

        return Ok(result);
    }
}