using Pay.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Contracts
{
    public interface IEfficiencyRepository : IGenericRepository<Efficiency>
    {
        Task<Efficiency?> GetByProductionIdAsync(int productionId, CancellationToken ct = default);
        Task<IEnumerable<Efficiency>> GetByDateRangeAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
    }
}
