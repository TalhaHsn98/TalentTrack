using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalentTrack.Application.Interfaces;

namespace TalentTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(
        IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("trainees")]
    public async Task<IActionResult> GetTrainees()
    {
        var trainees =
            await _userService.GetTraineesAsync();

        return Ok(trainees);
    }

    [HttpGet("mentors")]
    public async Task<IActionResult> GetMentors()
    {
        var mentors =
            await _userService.GetMentorsAsync();

        return Ok(mentors);
    }

    [HttpGet("trainees/{id}")]
    public async Task<IActionResult>
    GetTraineeById(int id)
    {
        var trainee =
            await _userService
                .GetTraineeByIdAsync(id);

        if (trainee == null)
        {
            return NotFound();
        }

        return Ok(trainee);
    }

    [HttpGet("trainees/{id}/projects")]
    public async Task<IActionResult>
    GetTraineeProjects(int id)
    {
        var projects =
            await _userService
                .GetTraineeProjectsAsync(id);

        return Ok(projects);
    }

    [HttpGet("trainees/{id}/skills")]
    public async Task<IActionResult>
    GetTraineeSkills(int id)
    {
        var skills =
            await _userService
                .GetTraineeSkillsAsync(id);

        return Ok(skills);
    }
}