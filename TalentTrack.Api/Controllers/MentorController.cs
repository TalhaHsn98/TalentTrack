using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalentTrack.Application.DTOs.Mentor;
using TalentTrack.Application.Interfaces;

namespace TalentTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MentorController : ControllerBase
{
    private readonly IMentorService _mentorService;

    public MentorController(IMentorService mentorService)
    {
        _mentorService = mentorService;
    }

    [Authorize(Roles = "CEO,Admin")]
    [HttpPost("assign")]
    public async Task<IActionResult> AssignMentor(
        AssignMentorDto request)
    {
        await _mentorService.AssignMentorAsync(request);

        return Ok(new
        {
            message = "Mentor assigned successfully"
        });
    }

    [Authorize]
    [HttpGet("{mentorId}/trainees")]
    public async Task<IActionResult> GetMentorTrainees(
        int mentorId)
    {
        var trainees =
            await _mentorService.GetMentorTraineesAsync(mentorId);

        return Ok(trainees);
    }
}