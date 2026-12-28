using Pay.Application.DTOs;
using Pay.Application.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Contract
{
    public interface IEmployeeService
    {
        Task<EmployeeDto> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<EmployeeDto>> GetAllAsync(bool onlyActive = false, CancellationToken ct = default);
        Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request, CancellationToken ct = default);
        Task<EmployeeDto> UpdateAsync(int id, UpdateEmployeeRequest request, CancellationToken ct = default);
        Task DeactivateAsync(int id, CancellationToken ct = default);
    }
}
