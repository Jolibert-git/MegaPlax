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
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Product?> GetByProductCodeAsync(string productCode, CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .FirstOrDefaultAsync(p => p.ProductCode.ToLower() == productCode.ToLower(), ct);

        public async Task<IEnumerable<Product>> GetByNameAsync(string name, CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .Where(p => p.ProductName.ToLower().Contains(name.ToLower()))
                           .ToListAsync(ct);

        public async Task<IEnumerable<Product>> GetAllActiveAsync(CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .Where(p => p.IsActive)
                           .ToListAsync(ct);

        
    }
}
