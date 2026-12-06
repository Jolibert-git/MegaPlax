using Pay.Application.DTOs;
using Pay.Application.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Contract
{
    public interface IProductService
    {
        Task<ProductDto> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<ProductDto>> GetAllAsync(bool onlyActive = false, CancellationToken ct = default);
        Task<IEnumerable<ProductDto>> SearchByNameAsync(string name, CancellationToken ct = default);
        Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken ct = default);
        Task<ProductDto> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct = default);
        Task DeactivateAsync(int id, CancellationToken ct = default);
    }
}
