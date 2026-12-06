using Pay.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Contracts
{
    public interface IMachineProductStandardRepository : IGenericRepository<MachineProductStandard>
    {
        Task<MachineProductStandard?> GetByMachineAndProductAsync(int cuttingMachineId, int productId, CancellationToken ct = default);
        Task<IEnumerable<MachineProductStandard>> GetByMachineIdAsync(int cuttingMachineId, CancellationToken ct = default);
        Task<IEnumerable<MachineProductStandard>> GetByProductIdAsync(int productId, CancellationToken ct = default);
    }
}
