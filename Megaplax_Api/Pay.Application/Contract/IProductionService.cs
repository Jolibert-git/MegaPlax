using Pay.Application.DTOs;
using Pay.Application.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Contract
{
    public interface IProductionService
    {
        Task<ProductionDto> GetByIdAsync(int id, CancellationToken ct);
        Task<IEnumerable<ProductionDto>> GetByDateAsync(DateOnly date, CancellationToken ct = default);
        Task<IEnumerable<ProductionDto>> GetByDateRangeAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
        Task<IEnumerable<ProductionDto>> GetByOperatorIdAsync(int operatorId, CancellationToken ct = default);
        Task<IEnumerable<ProductionDto>> GetByMachineIdAsync(int cuttingMachineId, CancellationToken ct = default);
        Task<ProductionDto> CreateAsync(CreateProductionRequest request, CancellationToken ct = default);
        Task<ProductionDto> UpdateAsync(int id, UpdateProductionRequest request, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<int>> GetLastFiveDaysAsync(CancellationToken ct = default);
    }
}
