using Pay.Application.DTOs;
using Pay.Application.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Contract
{
    public interface ICuttingMachineService
    {
        Task<CuttingMachineDto> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<CuttingMachineDto>> GetAllAsync(bool onlyActive = false, CancellationToken ct = default);
        Task<CuttingMachineDto> CreateAsync(CreateCuttingMachineRequest request, CancellationToken ct = default);
        Task<CuttingMachineDto> UpdateAsync(int id, UpdateCuttingMachineRequest request, CancellationToken ct = default);
        Task DeactivateAsync(int id, CancellationToken ct = default);
    }
}
