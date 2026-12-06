using Microsoft.AspNetCore.Mvc;
using Pay.Application.Contract;
using Pay.Application.DTOs;
using Pay.Application.Responses;

namespace Pay.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class EfficienciesController : ControllerBase
    {
        private readonly IEfficiencyService _service;

        public EfficienciesController(IEfficiencyService service) => _service = service;

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct = default)
        {
            var data = await _service.GetByIdAsync(id, ct);
            return Ok(ApiResponses<EfficiencyDto>.Ok(data));
        }

        [HttpGet("by-production/{productionId:int}")]
        public async Task<IActionResult> GetByProduction(int productionId, CancellationToken ct = default)
        {
            var data = await _service.GetByProductionIdAsync(productionId, ct);
            return Ok(ApiResponses<EfficiencyDto>.Ok(data));
        }

        [HttpGet("by-date-range")]
        public async Task<IActionResult> GetByDateRange( DateOnly from, DateOnly to, CancellationToken ct = default)
        {
            var data = await _service.GetByDateRangeAsync(from, to, ct);
            return Ok(ApiResponses<IEnumerable<EfficiencyDto>>.Ok(data));
        }

        [HttpPost("production/{productionId:int}")]
        public async Task<IActionResult> Register(int productionId, CancellationToken ct = default)
        {
            var data = await _service.RegisterAsync(productionId, ct);
            return CreatedAtAction(nameof(GetById), new { id = data.EfficiencyId },
                ApiResponses<EfficiencyDto>.Created(data, "Efficiency registered successfully"));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            await _service.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}
