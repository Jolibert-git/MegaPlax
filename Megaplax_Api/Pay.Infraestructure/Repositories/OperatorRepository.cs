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
    public class OperatorRepository : GenericRepository<Operator>, IOperatorRepository
    {
        public OperatorRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Operator?> GetByEmployeeCodeAsync(string employeeCode, CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .FirstOrDefaultAsync(o => o.EmployeeCode.ToLower() == employeeCode.ToLower(), ct);

        public async Task<IEnumerable<Operator>> GetByNameAsync(string name, CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .Where(o => o.FirstName.ToLower().Contains(name.ToLower())
                                    || o.LastName.ToLower().Contains(name.ToLower()))
                           .ToListAsync(ct);

        public async Task<IEnumerable<Operator>> GetAllActiveAsync(CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .Where(o => o.IsActive)
                           .ToListAsync(ct);
    }
}
