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
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool onlyActive = false, CancellationToken ct = default)
        {
            var data = await _service.GetAllAsync(onlyActive, ct);
            return Ok(ApiResponses<IEnumerable<ProductDto>>.Ok(data));
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string name, CancellationToken ct = default)
        {
            var data = await _service.SearchByNameAsync(name, ct);
            return Ok(ApiResponses<IEnumerable<ProductDto>>.Ok(data));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct = default)
        {
            var data = await _service.GetByIdAsync(id, ct);
            return Ok(ApiResponses<ProductDto>.Ok(data));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductRequest request, CancellationToken ct = default)
        {
            var data = await _service.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = data.ProductId },
                ApiResponses<ProductDto>.Created(data, "Product created successfully"));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest request, CancellationToken ct = default)
        {
            var data = await _service.UpdateAsync(id, request, ct);
            return Ok(ApiResponses<ProductDto>.Ok(data, "Product updated successfully"));
        }

        /// <summary>Desactiva el producto (soft delete).</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Deactivate(int id, CancellationToken ct = default)
        {
            await _service.DeactivateAsync(id, ct);
            return NoContent();
        }
    }
}
