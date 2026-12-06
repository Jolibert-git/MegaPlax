using Microsoft.EntityFrameworkCore;
using Pay.Domain.Contracts;
using Pay.Domain.Entities;
using Pay.Persistnces.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Infraestructure.Repositories
{
    public class EfficiencyRepository : GenericRepository<Efficiency>, IEfficiencyRepository
    {
        public EfficiencyRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Efficiency?> GetByProductionIdAsync(int productionId, CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .FirstOrDefaultAsync(e => e.ProductionId == productionId, ct);

        public async Task<IEnumerable<Efficiency>> GetByDateRangeAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .Include(e => e.Production)
                           .Where(e => e.Production.ProductionDate >= from
                                    && e.Production.ProductionDate <= to)
                           .ToListAsync(ct);
    }
}
