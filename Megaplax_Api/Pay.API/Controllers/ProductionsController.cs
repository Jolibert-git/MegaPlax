using Microsoft.AspNetCore.Mvc;
using Pay.Application.Contract;
using Pay.Application.DTOs;
using Pay.Application.Request;
using Pay.Application.Responses;
using Pay.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Pay.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ProductionsController : ControllerBase
    {
        private readonly IProductionService _service;

        public ProductionsController(IProductionService service) => _service = service;

        [HttpGet("by-id")]
        public async Task<IActionResult> GetById(int Id, CancellationToken ct)
        {
            var data = await _service.GetByIdAsync(Id, ct);
            return Ok(ApiResponses<ProductionDto>.Ok(data));
        }


        [HttpGet("by-date")]
        public async Task<IActionResult> GetByDate(DateOnly date, CancellationToken ct = default)
        {
            var data = await _service.GetByDateAsync(date, ct);
            return Ok(ApiResponses<IEnumerable<ProductionDto>>.Ok(data));
        }

        [HttpGet("last-five-days")]
        public async Task<IActionResult> GetLastFiveDays(CancellationToken ct = default)
        {
            var data = await _service.GetLastFiveDaysAsync(ct);
            return Ok(ApiResponses<IEnumerable<int>>.Ok(data));
        }


        [HttpGet("by-date-range")]
        public async Task<IActionResult> GetByDateRange([FromQuery] DateOnly from, [FromQuery] DateOnly to, CancellationToken ct = default)
        {
            var data = await _service.GetByDateRangeAsync(from, to, ct);
            return Ok(ApiResponses<IEnumerable<ProductionDto>>.Ok(data));
        }

        [HttpGet("by-operator/{operatorId:int}")]
        public async Task<IActionResult> GetByOperator(int operatorId, CancellationToken ct = default)
        {
            var data = await _service.GetByOperatorIdAsync(operatorId, ct);
            return Ok(ApiResponses<IEnumerable<ProductionDto>>.Ok(data));
        }

        [HttpGet("by-machine/{cuttingMachineId:int}")]
        public async Task<IActionResult> GetByMachine(int cuttingMachineId, CancellationToken ct = default)
        {
            var data = await _service.GetByMachineIdAsync(cuttingMachineId, ct);
            return Ok(ApiResponses<IEnumerable<ProductionDto>>.Ok(data));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductionRequest request, CancellationToken ct = default)
        {
            var data = await _service.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = data.ProductionId },
                ApiResponses<ProductionDto>.Created(data, "Production created successfully"));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateProductionRequest request, CancellationToken ct = default)
        {
            var data = await _service.UpdateAsync(id, request, ct);
            return Ok(ApiResponses<ProductionDto>.Ok(data, "Production updated successfully"));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            await _service.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}
