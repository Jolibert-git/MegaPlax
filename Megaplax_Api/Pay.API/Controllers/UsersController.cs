using Microsoft.AspNetCore.Mvc;
using Pay.Application.Contract;
using Pay.Application.DTOs;
using Pay.Application.Request;
using Pay.Application.Responses;

namespace Pay.API.Controllers
{
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;

        public UsersController(IUserService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct = default)
            => Ok(ApiResponses<IEnumerable<UserDto>>.Ok(await _service.GetAllAsync(ct)));

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserRequest request, CancellationToken ct = default)
            => Ok(ApiResponses<UserDto>.Created(await _service.CreateAsync(request, ct), "User created successfully"));

        [HttpPut("{userId:int}/roles")]
        public async Task<IActionResult> SetRoles(int userId, SetRolesRequest request, CancellationToken ct = default)
            => Ok(ApiResponses<UserDto>.Ok(await _service.SetRolesAsync(userId, request, ct), "Roles updated"));

        [HttpPut("{userId:int}/activate")]
        public async Task<IActionResult> Activate(int userId, CancellationToken ct = default)
        {
            await _service.SetActiveAsync(userId, true, ct);
            return NoContent();
        }

        [HttpPut("{userId:int}/deactivate")]
        public async Task<IActionResult> Deactivate(int userId, CancellationToken ct = default)
        {
            await _service.SetActiveAsync(userId, false, ct);
            return NoContent();
        }

        [HttpPut("{userId:int}/reset-password")]
        public async Task<IActionResult> ResetPassword(int userId, ResetPasswordRequest request, CancellationToken ct = default)
        {
            await _service.ResetPasswordAsync(userId, request, ct);
            return NoContent();
        }
    }
}

