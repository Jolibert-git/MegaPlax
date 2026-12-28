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
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Employee?> GetByCodeAsync(string employeeCode, CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .FirstOrDefaultAsync(e => e.EmployeeCode == employeeCode, ct);

        public async Task<Employee?> GetByIdWithUserAsync(int id, CancellationToken ct = default)
            => await _dbSet.Include(e => e.User)
                           .FirstOrDefaultAsync(e => e.Id == id, ct);

        public async Task<IEnumerable<Employee>> GetAllWithUserAsync(CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .Include(e => e.User)
                           .OrderBy(e => e.Id)
                           .ToListAsync(ct);
    }
}

