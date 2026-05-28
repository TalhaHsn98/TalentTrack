using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalentTrack.Application.DTOs.Attendance;
using TalentTrack.Application.Interfaces;

namespace TalentTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _attendanceService;

    public AttendanceController(
        IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    [Authorize]
    [HttpPost("mark")]
    public async Task<IActionResult> MarkAttendance(
        MarkAttendanceDto request)
    {
        var result =
            await _attendanceService.MarkAttendanceAsync(request);

        return Ok(new
        {
            message = result
        });
    }

    [Authorize]
    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserAttendance(
        int userId)
    {
        var attendance =
            await _attendanceService
                .GetUserAttendanceAsync(userId);

        return Ok(attendance);
    }

    [Authorize(Roles = "CEO,Admin")]
    [HttpGet("all")]
    public async Task<IActionResult> GetAllAttendance()
    {
        var attendance =
            await _attendanceService.GetAllAttendanceAsync();

        return Ok(attendance);
    }
}