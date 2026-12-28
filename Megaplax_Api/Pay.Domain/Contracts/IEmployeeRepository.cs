using Pay.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Contracts
{
    public interface IEmployeeRepository : IGenericRepository<Employee>
    {
        Task<Employee?> GetByCodeAsync(string employeeCode, CancellationToken ct = default);

        // Con seguimiento y con su cuenta, para modificar empleado y usuario juntos
        Task<Employee?> GetByIdWithUserAsync(int id, CancellationToken ct = default);

        Task<IEnumerable<Employee>> GetAllWithUserAsync(CancellationToken ct = default);
    }
}

