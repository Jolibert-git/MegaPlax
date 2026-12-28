using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Pay.Application.Contract;
using Pay.Application.DTOs;
using Pay.Application.Request;
using Pay.Domain.Contracts;
using Pay.Domain.Entities;
using Pay.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Serviceses
{
    internal class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _users;
        private readonly IUnitOfWork _uow;
        private readonly IConfiguration _config;

        public AuthService(UserManager<AppUser> users, IUnitOfWork uow, IConfiguration config)
        {
            _users = users;
            _uow = uow;
            _config = config;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
        {
            // Mismo mensaje si el usuario no existe o la contraseña falla
            var invalid = new AppException("Código de empleado o contraseña incorrectos.", HttpStatusCode.Unauthorized);

            var user = await _users.FindByNameAsync(request.EmployeeCode.Trim()) ?? throw invalid;

            if (!await _users.CheckPasswordAsync(user, request.Password))
                throw invalid;

            var employee = await _uow._employees.GetByIdAsync(user.EmployeeId, ct);
            if (!user.IsActive || employee is null || !employee.IsActive)
                throw new AppException("La cuenta está desactivada.", HttpStatusCode.Forbidden);

            var roles = (await _users.GetRolesAsync(user)).ToList();
            var (token, expires) = CreateToken(user, employee, roles);

            return new LoginResponse
            {
                Token = token,
                ExpiresAt = expires,
                User = new CurrentUserDto
                {
                    UserId = user.Id,
                    EmployeeId = employee.Id,
                    EmployeeCode = employee.EmployeeCode,
                    FullName = $"{employee.FirstName} {employee.LastName}",
                    Roles = roles
                }
            };
        }

        public async Task ChangePasswordAsync(int userId, ChangePasswordRequest request, CancellationToken ct = default)
        {
            var user = await _users.FindByIdAsync(userId.ToString())
                ?? throw new NotFoundException(nameof(AppUser), userId);

            var result = await _users.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
                throw new BussinessRuleException(string.Join(" ", result.Errors.Select(e => e.Description)));
        }

        private (string token, DateTime expires) CreateToken(AppUser user, Employee employee, IList<string> roles)
        {
            var secret = _config["llavejwt"]
                ?? throw new InvalidOperationException("Falta la configuración 'llavejwt'.");

            var hours = int.TryParse(_config["Jwt:ExpireHours"], out var h) ? h : 12;
            var expires = DateTime.UtcNow.AddHours(hours);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.UniqueName, employee.EmployeeCode),
                new("employeeId", employee.Id.ToString()),
                new("fullName", $"{employee.FirstName} {employee.LastName}")
            };
            claims.AddRange(roles.Select(r => new Claim("role", r)));

            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
                SecurityAlgorithms.HmacSha256);

            var jwt = new JwtSecurityToken(claims: claims, expires: expires, signingCredentials: credentials);
            return (new JwtSecurityTokenHandler().WriteToken(jwt), expires);
        }
    }
}
