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
    public class CuttingMachineRepository : GenericRepository<CuttingMachine>, ICuttingMachineRepository
    {
        public CuttingMachineRepository(ApplicationDbContext context) : base(context)
        {
        }

        //corregir el error de que .ToLower no puede trabajar con numero por lo que te dara error al poner un numero como codigo

        public async Task<CuttingMachine?> GetByMachineCodeAsync(string machineCode, CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .FirstOrDefaultAsync(m => m.MachineCode.ToLower() == machineCode.ToLower(), ct);

        public async Task<IEnumerable<CuttingMachine>> GetAllActiveAsync(CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .Where(m => m.IsActive)
                           .ToListAsync(ct);
    }
}
