using Microsoft.AspNetCore.Mvc;
using Pay.Application.Contract;
using Pay.Application.DTOs;
using Pay.Application.Request;
using Pay.Application.Responses;

namespace Pay.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CuttingMachinesController : ControllerBase
    {
        private readonly ICuttingMachineService _service;

        public CuttingMachinesController(ICuttingMachineService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll(bool onlyActive = false, CancellationToken ct = default)
        {
            var data = await _service.GetAllAsync(onlyActive, ct);
            return Ok(ApiResponses<IEnumerable<CuttingMachineDto>>.Ok(data));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct = default)
        {
            var data = await _service.GetByIdAsync(id, ct);
            return Ok(ApiResponses<CuttingMachineDto>.Ok(data));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCuttingMachineRequest request, CancellationToken ct = default)
        {
            var data = await _service.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = data.CuttingMachineId },
                ApiResponses<CuttingMachineDto>.Created(data, "Cutting machine created successfully"));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCuttingMachineRequest request, CancellationToken ct = default)
        {
            var data = await _service.UpdateAsync(id, request, ct);
            return Ok(ApiResponses<CuttingMachineDto>.Ok(data, "Cutting machine updated successfully"));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Deactivate(int id, CancellationToken ct = default)
        {
            await _service.DeactivateAsync(id, ct);
            return NoContent();
        }
    }
}
