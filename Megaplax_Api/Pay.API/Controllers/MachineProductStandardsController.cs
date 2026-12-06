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
    public class MachineProductStandardsController : ControllerBase
    {
        private readonly IMachineProductStandardService _service;

        public MachineProductStandardsController(IMachineProductStandardService service) => _service = service;

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct = default)
        {
            var data = await _service.GetByIdAsync(id, ct);
            return Ok(ApiResponses<MachineProductStandardDto>.Ok(data));
        }

        [HttpGet("by-machine/{cuttingMachineId:int}")]
        public async Task<IActionResult> GetByMachine(int cuttingMachineId, CancellationToken ct = default)
        {
            var data = await _service.GetByMachineIdAsync(cuttingMachineId, ct);
            return Ok(ApiResponses<IEnumerable<MachineProductStandardDto>>.Ok(data));
        }

        [HttpGet("by-product/{productId:int}")]
        public async Task<IActionResult> GetByProduct(int productId, CancellationToken ct = default)
        {
            var data = await _service.GetByProductIdAsync(productId, ct);
            return Ok(ApiResponses<IEnumerable<MachineProductStandardDto>>.Ok(data));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMachineProductStandardRequest request, CancellationToken ct = default)
        {
            var data = await _service.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = data.MachineProductStandardId },
                ApiResponses<MachineProductStandardDto>.Created(data, "Standard created successfully"));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateMachineProductStandardRequest request, CancellationToken ct = default)
        {
            var data = await _service.UpdateAsync(id, request, ct);
            return Ok(ApiResponses<MachineProductStandardDto>.Ok(data, "Standard updated successfully"));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            await _service.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}
