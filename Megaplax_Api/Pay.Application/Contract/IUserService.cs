using Pay.Application.DTOs;
using Pay.Application.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Contract
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllAsync(CancellationToken ct = default);
        Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct = default);
        Task<UserDto> SetRolesAsync(int userId, SetRolesRequest request, CancellationToken ct = default);
        Task SetActiveAsync(int userId, bool isActive, CancellationToken ct = default);
        Task ResetPasswordAsync(int userId, ResetPasswordRequest request, CancellationToken ct = default);
    }
}
