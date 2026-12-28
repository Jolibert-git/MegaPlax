using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pay.Application.Contract;
using Pay.Application.DTOs;
using Pay.Application.Request;
using Pay.Application.Responses;
using Pay.Domain.Core;

namespace Pay.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeesController(IEmployeeService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll(bool onlyActive = false, CancellationToken ct = default)
            => Ok(ApiResponses<IEnumerable<EmployeeDto>>.Ok(await _service.GetAllAsync(onlyActive, ct)));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct = default)
            => Ok(ApiResponses<EmployeeDto>.Ok(await _service.GetByIdAsync(id, ct)));

        [HttpPost]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Create(CreateEmployeeRequest request, CancellationToken ct = default)
        {
            var data = await _service.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = data.Id },
                ApiResponses<EmployeeDto>.Created(data, "Employee created successfully"));
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeRequest request, CancellationToken ct = default)
            => Ok(ApiResponses<EmployeeDto>.Ok(await _service.UpdateAsync(id, request, ct), "Employee updated successfully"));

        [HttpDelete("{id:int}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Deactivate(int id, CancellationToken ct = default)
        {
            await _service.DeactivateAsync(id, ct);
            return NoContent();
        }
    }
}
