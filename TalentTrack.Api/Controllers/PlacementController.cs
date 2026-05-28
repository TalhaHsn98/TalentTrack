using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalentTrack.Application.DTOs.Placement;
using TalentTrack.Application.Interfaces;

namespace TalentTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlacementController : ControllerBase
{
    private readonly IPlacementService _placementService;

    public PlacementController(
        IPlacementService placementService)
    {
        _placementService = placementService;
    }

    [Authorize(Roles = "CEO,Admin")]
    [HttpPost("mark")]
    public async Task<IActionResult> MarkPlacement(
        UpdatePlacementDto request)
    {
        var result =
            await _placementService.MarkPlacementAsync(request);

        return Ok(new
        {
            message = result
        });
    }

    [Authorize(Roles = "CEO,Admin,Mentor")]
    [HttpGet("placed")]
    public async Task<IActionResult> GetPlaced()
    {
        var result =
            await _placementService.GetPlacedTraineesAsync();

        return Ok(result);
    }

    [Authorize(Roles = "CEO,Admin,Mentor")]
    [HttpGet("unplaced")]
    public async Task<IActionResult> GetUnplaced()
    {
        var result =
            await _placementService.GetUnplacedTraineesAsync();

        return Ok(result);
    }
}