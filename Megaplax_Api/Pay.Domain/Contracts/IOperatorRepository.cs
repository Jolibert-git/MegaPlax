using Pay.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Contracts
{
    public interface IOperatorRepository : IGenericRepository<Operator>
    {
        Task<Operator?> GetByEmployeeCodeAsync(string employeeCode, CancellationToken ct = default);
        Task<IEnumerable<Operator>> GetByNameAsync(string name, CancellationToken ct = default);
        Task<IEnumerable<Operator>> GetAllActiveAsync(CancellationToken ct = default);
    }
}
