using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalentTrack.Application.DTOs.Auth;
using TalentTrack.Application.Interfaces;

namespace TalentTrack.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            RegisterRequestDto request)
        {
            try
            {
                var result = await _authService.RegisterAsync(request);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginRequestDto request)
        {
            var result = await _authService.LoginAsync(request);

            if (result == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password"
                });
            }

            return Ok(result);
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            var fullName = User.Claims
                .FirstOrDefault(x => x.Type == "FullName")?.Value;

            var email = User.Claims
                .FirstOrDefault(x => x.Type.Contains("email"))?.Value;

            var role = User.Claims
                .FirstOrDefault(x => x.Type.Contains("role"))?.Value;

            return Ok(new
            {
                FullName = fullName,
                Email = email,
                Role = role
            });
        }

        [Authorize(Roles = "CEO")]
        [HttpGet("ceo-dashboard")]
        public IActionResult CeoDashboard()
        {
            return Ok(new
            {
                Message = "Welcome CEO"
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-dashboard")]
        public IActionResult AdminDashboard()
        {
            return Ok(new
            {
                Message = "Welcome Admin"
            });
        }
    }
}
