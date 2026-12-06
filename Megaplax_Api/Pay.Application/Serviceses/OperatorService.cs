using AutoMapper;
using FluentValidation;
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
    public class OperatorService : IOperatorService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        

        public OperatorService(
            IUnitOfWork uow,
            IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<OperatorDto> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow._operators.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(Operator), id);
            return _mapper.Map<OperatorDto>(entity);
        }

        public async Task<IEnumerable<OperatorDto>> GetAllAsync(bool onlyActive = false, CancellationToken ct = default)
        {
            var list = onlyActive
                ? await _uow._operators.GetAllActiveAsync(ct)
                : await _uow._operators.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<OperatorDto>>(list);
        }

        public async Task<IEnumerable<OperatorDto>> SearchByNameAsync(string name, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new BadRequestException("El nombre a buscar es requerido.");

            var list = await _uow._operators.GetByNameAsync(name.Trim(), ct);
            return _mapper.Map<IEnumerable<OperatorDto>>(list);
        }

        public async Task<OperatorDto> CreateAsync(CreateOperatorRequest request, CancellationToken ct = default)
        {

            if (await _uow._operators.GetByEmployeeCodeAsync(request.EmployeeCode.Trim(), ct) is not null)
                throw new BussinessRuleException($"Ya existe un operador con el código '{request.EmployeeCode}'.");

            var entity = _mapper.Map<Operator>(request);
            await _uow._operators.AddAsync(entity, ct);
            await _uow.SaveChanges(ct);

            return _mapper.Map<OperatorDto>(entity);
        }

        public async Task<OperatorDto> UpdateAsync(int id, UpdateOperatorRequest request, CancellationToken ct = default)
        {

            var entity = await _uow._operators.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(Operator), id);

            var duplicate = await _uow._operators.GetByEmployeeCodeAsync(request.EmployeeCode.Trim(), ct);

            if (duplicate is not null && duplicate.Id != id)
                throw new BussinessRuleException($"Ya existe un operador con el código '{request.EmployeeCode}'.");

            _mapper.Map(request, entity);
            _uow._operators.Update(entity);
            await _uow.SaveChanges(ct);

            return _mapper.Map<OperatorDto>(entity);
        }

        public async Task DeactivateAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow._operators.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(Operator), id);

            if (!entity.IsActive)
                throw new BussinessRuleException("El operador ya está inactivo.");

            entity.IsActive = false;
            _uow._operators.Update(entity);
            await _uow.SaveChanges(ct);
        }
    }
}
