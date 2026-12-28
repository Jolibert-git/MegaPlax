using Pay.Application.DTOs;
using Pay.Application.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Contract
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
        Task ChangePasswordAsync(int userId, ChangePasswordRequest request, CancellationToken ct = default);
    }
}
