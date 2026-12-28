using Microsoft.AspNetCore.Identity;
using Pay.Application.Contract;
using Pay.Application.DTOs;
using Pay.Application.Request;
using Pay.Domain.Contracts;
using Pay.Domain.Entities;
using Pay.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Serviceses
{
    public class UserService : IUserService
    {
        private readonly UserManager<AppUser> _users;
        private readonly IUnitOfWork _uow;

        public UserService(UserManager<AppUser> users, IUnitOfWork uow)
        {
            _users = users;
            _uow = uow;
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync(CancellationToken ct = default)
        {
            var employees = (await _uow._employees.GetAllWithUserAsync(ct))
                .Where(e => e.User is not null);

            var result = new List<UserDto>();
            foreach (var e in employees)
                result.Add(await ToDtoAsync(e.User!, e));
            return result;
        }

        public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
        {
            var employee = await _uow._employees.GetByIdWithUserAsync(request.EmployeeId, ct)
                ?? throw new NotFoundException(nameof(Employee), request.EmployeeId);

            if (!employee.IsActive)
                throw new BussinessRuleException("El empleado está inactivo.");

            if (employee.User is not null)
                throw new BussinessRuleException("Este empleado ya tiene una cuenta de acceso.");

            var user = new AppUser
            {
                UserName = employee.EmployeeCode,   // inicia sesión con su código de empleado
                EmployeeId = employee.Id,
                IsActive = true
            };

            var created = await _users.CreateAsync(user, request.Password);
            if (!created.Succeeded) throw IdentityError(created);

            var roles = await _users.AddToRolesAsync(user, request.Roles.Distinct());
            if (!roles.Succeeded)
            {
                await _users.DeleteAsync(user); // no deja una cuenta sin roles
                throw IdentityError(roles);
            }

            return await ToDtoAsync(user, employee);
        }

        public async Task<UserDto> SetRolesAsync(int userId, SetRolesRequest request, CancellationToken ct = default)
        {
            var user = await FindAsync(userId);

            var current = await _users.GetRolesAsync(user);
            var wanted = request.Roles.Distinct().ToList();

            var remove = await _users.RemoveFromRolesAsync(user, current.Except(wanted));
            if (!remove.Succeeded) throw IdentityError(remove);

            var add = await _users.AddToRolesAsync(user, wanted.Except(current));
            if (!add.Succeeded) throw IdentityError(add);

            var employee = await _uow._employees.GetByIdAsync(user.EmployeeId, ct);
            return await ToDtoAsync(user, employee!);
        }

        public async Task SetActiveAsync(int userId, bool isActive, CancellationToken ct = default)
        {
            var user = await FindAsync(userId);

            if (isActive)
            {
                var employee = await _uow._employees.GetByIdAsync(user.EmployeeId, ct);
                if (employee is null || !employee.IsActive)
                    throw new BussinessRuleException("No se puede activar la cuenta de un empleado inactivo.");
            }

            user.IsActive = isActive;
            var result = await _users.UpdateAsync(user);
            if (!result.Succeeded) throw IdentityError(result);
        }

        public async Task ResetPasswordAsync(int userId, ResetPasswordRequest request, CancellationToken ct = default)
        {
            var user = await FindAsync(userId);
            var token = await _users.GeneratePasswordResetTokenAsync(user);
            var result = await _users.ResetPasswordAsync(user, token, request.NewPassword);
            if (!result.Succeeded) throw IdentityError(result);
        }

        private async Task<AppUser> FindAsync(int userId)
            => await _users.FindByIdAsync(userId.ToString())
               ?? throw new NotFoundException(nameof(AppUser), userId);

        private async Task<UserDto> ToDtoAsync(AppUser user, Employee employee) => new()
        {
            UserId = user.Id,
            EmployeeId = employee.Id,
            EmployeeCode = employee.EmployeeCode,
            FullName = $"{employee.FirstName} {employee.LastName}",
            IsActive = user.IsActive,
            Roles = (await _users.GetRolesAsync(user)).ToList()
        };

        private static BussinessRuleException IdentityError(IdentityResult r)
            => new(string.Join(" ", r.Errors.Select(e => e.Description)));
    }
}

