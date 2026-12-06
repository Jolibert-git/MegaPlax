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
    public class ProductionRepository : GenericRepository<Production>, IProductionRepository
    {
        public ProductionRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Production?> GetWithDetailsAsync(int productionId, CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .Include(p => p.Operator)
                           .Include(p => p.CuttingMachine)
                           .Include(p => p.Product)
                           .Include(p => p.Efficiency)
                           .FirstOrDefaultAsync(p => p.ProductId == productionId, ct);

        public async Task<IEnumerable<Production>> GetByDateAsync(DateOnly date, CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .Where(p => p.ProductionDate == date)
                           .ToListAsync(ct);

        public async Task<IEnumerable<Production>> GetByDateRangeAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .Where(p => p.ProductionDate >= from && p.ProductionDate <= to)
                           .ToListAsync(ct);

        public async Task<IEnumerable<Production>> GetByOperatorIdAsync(int operatorId, CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .Where(p => p.OperatorId == operatorId)
                           .ToListAsync(ct);

        public async Task<IEnumerable<Production>> GetByMachineIdAsync(int cuttingMachineId, CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .Where(p => p.CuttingMachineId == cuttingMachineId)
                           .ToListAsync(ct);

        public async Task<Dictionary<DateOnly, int>> GetDailyTotalsAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
           => await _dbSet.AsNoTracking()
                   .Where(p => p.ProductionDate >= from && p.ProductionDate <= to)
                   .GroupBy(p => p.ProductionDate)
                   .Select(g => new { Date = g.Key, Total = g.Sum(p => p.ActualBales) })
                   .ToDictionaryAsync(x => x.Date, x => x.Total, ct);
    }
}
