using Pay.Application.DTOs;
using Pay.Application.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Contract
{
    public interface IMachineProductStandardService
    {
        Task<MachineProductStandardDto> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<MachineProductStandardDto>> GetByMachineIdAsync(int cuttingMachineId, CancellationToken ct = default);
        Task<IEnumerable<MachineProductStandardDto>> GetByProductIdAsync(int productId, CancellationToken ct = default);
        Task<MachineProductStandardDto> CreateAsync(CreateMachineProductStandardRequest request, CancellationToken ct = default);
        Task<MachineProductStandardDto> UpdateAsync(int id, UpdateMachineProductStandardRequest request, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
