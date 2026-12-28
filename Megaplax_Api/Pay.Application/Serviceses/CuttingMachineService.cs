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
    public class CuttingMachineService : ICuttingMachineService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public CuttingMachineService(
            IUnitOfWork uow,
            IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<CuttingMachineDto> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow._cuttingMachines.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(CuttingMachine), id);
            return _mapper.Map<CuttingMachineDto>(entity);
        }

        public async Task<IEnumerable<CuttingMachineDto>> GetAllAsync(bool onlyActive = false, CancellationToken ct = default)
        {

            var list = onlyActive
               ? await _uow._cuttingMachines.GetAllActiveAsync(ct)
               : await _uow._cuttingMachines.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<CuttingMachineDto>>(list.OrderBy(m => m.Id));
        }

        public async Task<CuttingMachineDto> CreateAsync(CreateCuttingMachineRequest request, CancellationToken ct = default)
        {

            if (await _uow._cuttingMachines.GetByMachineCodeAsync(request.MachineCode.Trim(), ct) is not null)
                throw new BussinessRuleException($"Ya existe una máquina con el código '{request.MachineCode}'.");

            var entity = _mapper.Map<CuttingMachine>(request);

            await _uow._cuttingMachines.AddAsync(entity, ct);

            await _uow.SaveChanges(ct);

            return _mapper.Map<CuttingMachineDto>(entity);
        }

        public async Task<CuttingMachineDto> UpdateAsync(int id, UpdateCuttingMachineRequest request, CancellationToken ct = default)
        {

            var entity = await _uow._cuttingMachines.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(CuttingMachine), id);

            var duplicate = await _uow._cuttingMachines.GetByMachineCodeAsync(request.MachineCode.Trim(), ct);
            if (duplicate is not null && duplicate.Id != id)
                throw new BussinessRuleException($"Ya existe una máquina con el código '{request.MachineCode}'.");

            _mapper.Map(request, entity);
            _uow._cuttingMachines.Update(entity);
            await _uow.SaveChanges(ct);

            return _mapper.Map<CuttingMachineDto>(entity);
        }

        public async Task DeactivateAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow._cuttingMachines.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(CuttingMachine), id);

            if (!entity.IsActive)
                throw new BussinessRuleException("La máquina ya está inactiva.");

            entity.IsActive = false;
            _uow._cuttingMachines.Update(entity);
            await _uow.SaveChanges(ct);
        }
    }
}
