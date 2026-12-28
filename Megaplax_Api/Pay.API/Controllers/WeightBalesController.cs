using Microsoft.AspNetCore.Mvc;
using Pay.Application.Contract;
using Pay.Application.DTOs;
using Pay.Application.Request;
using Pay.Application.Responses;
using Pay.Domain.Entities;

namespace Pay.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class WeightBalesController : ControllerBase
    {
        private readonly IWeightBaleService _service;

        public WeightBalesController(IWeightBaleService service) => _service = service;

        // GET api/WeightBales?date=2026-12-22&shift=D&cuttingMachineId=3
        [HttpGet]
        public async Task<IActionResult> GetFiltered(
            [FromQuery] DateOnly date,
            [FromQuery] Shift? shift,
            [FromQuery] int? cuttingMachineId,
            CancellationToken ct = default)
        {
            var data = await _service.GetFilteredAsync(date, shift, cuttingMachineId, ct);
            return Ok(ApiResponses<IEnumerable<WeightBaleDto>>.Ok(data));
        }

        // GET api/WeightBales/history
        [HttpGet("history")]
        public async Task<IActionResult> GetHistory(CancellationToken ct = default)
        {
            var data = await _service.GetHistoryAsync(ct);
            return Ok(ApiResponses<IEnumerable<WeightBaleHistoryDto>>.Ok(data));
        }

        // PUT api/WeightBales/cutter  (guardar y editar una cortadora)
        [HttpPut("cutter")]
        public async Task<IActionResult> SaveCutter(
            [FromBody] SaveCutterWeightsRequest request, CancellationToken ct = default)
        {
            var data = await _service.SaveCutterAsync(request, ct);
            return Ok(ApiResponses<IEnumerable<WeightBaleDto>>.Ok(data, "Weights saved successfully"));
        }

        // DELETE api/WeightBales/cutter?cuttingMachineId=3&weightDate=2026-12-22&shift=D
        [HttpDelete("cutter")]
        public async Task<IActionResult> DeleteCutter(
            [FromQuery] int cuttingMachineId,
            [FromQuery] DateOnly weightDate,
            [FromQuery] Shift shift,
            CancellationToken ct = default)
        {
            await _service.DeleteCutterAsync(cuttingMachineId, weightDate, shift, ct);
            return NoContent();
        }
    }
}
