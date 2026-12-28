using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pay.Application.Contract;
using Pay.Application.DTOs;
using Pay.Application.Request;
using Pay.Application.Responses;

namespace Pay.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service) => _service = service;

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct = default)
            => Ok(ApiResponses<LoginResponse>.Ok(await _service.LoginAsync(request, ct), "Login successful"));

        [HttpGet("me")]
        [Authorize]
        public IActionResult Me()
        {
            var me = new CurrentUserDto
            {
                UserId = int.Parse(User.FindFirst("sub")!.Value),
                EmployeeId = int.Parse(User.FindFirst("employeeId")!.Value),
                EmployeeCode = User.FindFirst("unique_name")!.Value,
                FullName = User.FindFirst("fullName")!.Value,
                Roles = User.FindAll("role").Select(c => c.Value).ToList()
            };
            return Ok(ApiResponses<CurrentUserDto>.Ok(me));
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, CancellationToken ct = default)
        {
            var userId = int.Parse(User.FindFirst("sub")!.Value);
            await _service.ChangePasswordAsync(userId, request, ct);
            return NoContent();
        }
    }
}
