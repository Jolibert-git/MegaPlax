using Pay.Application.DTOs;
using Pay.Application.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Contract
{
    public interface IOperatorService
    {
        Task<OperatorDto> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<OperatorDto>> GetAllAsync(bool onlyActive = false, CancellationToken ct = default);
        Task<IEnumerable<OperatorDto>> SearchByNameAsync(string name, CancellationToken ct = default);
        Task<OperatorDto> CreateAsync(CreateOperatorRequest request, CancellationToken ct = default);
        Task<OperatorDto> UpdateAsync(int id, UpdateOperatorRequest request, CancellationToken ct = default);
        Task DeactivateAsync(int id, CancellationToken ct = default);
    }
}
