using Pay.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Contracts
{
    public interface IProductionRepository : IGenericRepository<Production>
    {
        Task<Production?> GetWithDetailsAsync(int productionId, CancellationToken ct = default);
        Task<IEnumerable<Production>> GetByDateAsync(DateOnly date, CancellationToken ct = default);
        Task<IEnumerable<Production>> GetByDateRangeAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
        Task<IEnumerable<Production>> GetByOperatorIdAsync(int operatorId, CancellationToken ct = default);
        Task<IEnumerable<Production>> GetByMachineIdAsync(int cuttingMachineId, CancellationToken ct = default);
        Task<Dictionary<DateOnly, int>> GetDailyTotalsAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
    }
}
