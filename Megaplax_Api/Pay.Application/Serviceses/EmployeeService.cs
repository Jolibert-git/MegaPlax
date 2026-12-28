using AutoMapper;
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
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public EmployeeService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<EmployeeDto> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow._employees.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(Employee), id);
            return _mapper.Map<EmployeeDto>(entity);
        }

        public async Task<IEnumerable<EmployeeDto>> GetAllAsync(bool onlyActive = false, CancellationToken ct = default)
        {
            var list = await _uow._employees.GetAllAsync(ct);
            if (onlyActive) list = list.Where(e => e.IsActive);
            return _mapper.Map<IEnumerable<EmployeeDto>>(list.OrderBy(e => e.Id));
        }

        public async Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request, CancellationToken ct = default)
        {
            if (await _uow._employees.GetByCodeAsync(request.EmployeeCode.Trim(), ct) is not null)
                throw new BussinessRuleException($"Ya existe un empleado con el código '{request.EmployeeCode}'.");

            var entity = _mapper.Map<Employee>(request);
            entity.EmployeeCode = entity.EmployeeCode.Trim();

            await _uow._employees.AddAsync(entity, ct);
            await _uow.SaveChanges(ct);
            return _mapper.Map<EmployeeDto>(entity);
        }

        public async Task<EmployeeDto> UpdateAsync(int id, UpdateEmployeeRequest request, CancellationToken ct = default)
        {
            var entity = await _uow._employees.GetByIdWithUserAsync(id, ct)
                ?? throw new NotFoundException(nameof(Employee), id);

            var duplicate = await _uow._employees.GetByCodeAsync(request.EmployeeCode.Trim(), ct);
            if (duplicate is not null && duplicate.Id != id)
                throw new BussinessRuleException($"Ya existe un empleado con el código '{request.EmployeeCode}'.");

            // El código es el nombre de usuario: si cambia, la cuenta debe cambiar igual
            if (entity.User is not null && !string.Equals(entity.EmployeeCode, request.EmployeeCode.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new BussinessRuleException("No se puede cambiar el código de un empleado que ya tiene cuenta de acceso.");

            _mapper.Map(request, entity);
            await _uow.SaveChanges(ct);
            return _mapper.Map<EmployeeDto>(entity);
        }

        public async Task DeactivateAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow._employees.GetByIdWithUserAsync(id, ct)
                ?? throw new NotFoundException(nameof(Employee), id);

            if (!entity.IsActive)
                throw new BussinessRuleException("El empleado ya está inactivo.");

            entity.IsActive = false;
            if (entity.User is not null) entity.User.IsActive = false; // desactiva también su cuenta

            await _uow.SaveChanges(ct);
        }
    }
}
