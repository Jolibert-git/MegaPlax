using Pay.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Contract
{
    public interface IEfficiencyService
    {
        Task<EfficiencyDto> GetByIdAsync(int id, CancellationToken ct = default);
        Task<EfficiencyDto> GetByProductionIdAsync(int productionId, CancellationToken ct = default);
        Task<IEnumerable<EfficiencyDto>> GetByDateRangeAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
        Task<EfficiencyDto> RegisterAsync(int productionId, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
