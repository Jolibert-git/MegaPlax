using Pay.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Contracts
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<Product?> GetByProductCodeAsync(string productCode, CancellationToken ct = default);
        Task<IEnumerable<Product>> GetByNameAsync(string name, CancellationToken ct = default);
        Task<IEnumerable<Product>> GetAllActiveAsync(CancellationToken ct = default);
    }
}
