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
    public class MachineProductStandardRepository : GenericRepository<MachineProductStandard>, IMachineProductStandardRepository
    {
        public MachineProductStandardRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<MachineProductStandard?> GetByMachineAndProductAsync(int cuttingMachineId, int productId, CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .FirstOrDefaultAsync(s => s.CuttingMachineId == cuttingMachineId
                                                  && s.ProductId == productId, ct);

        public async Task<IEnumerable<MachineProductStandard>> GetByMachineIdAsync(int cuttingMachineId, CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .Include(s => s.Product)
                           .Where(s => s.CuttingMachineId == cuttingMachineId)
                           .ToListAsync(ct);

        public async Task<IEnumerable<MachineProductStandard>> GetByProductIdAsync(int productId, CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .Include(s => s.CuttingMachine)
                           .Where(s => s.ProductId == productId)
                           .ToListAsync(ct);
    }
}
