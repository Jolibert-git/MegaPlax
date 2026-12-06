using Pay.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Contracts
{
    public interface ICuttingMachineRepository : IGenericRepository<CuttingMachine>
    {
        Task<CuttingMachine?> GetByMachineCodeAsync(string machineCode, CancellationToken ct = default);
        Task<IEnumerable<CuttingMachine>> GetAllActiveAsync(CancellationToken ct = default);
    }
}
