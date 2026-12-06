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
    public class MachineProductStandardService : IMachineProductStandardService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
       

        public MachineProductStandardService(
            IUnitOfWork uow,
            IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        //Eso esta mal, proque la maquina no puede tener un standar sin el producto
        public async Task<MachineProductStandardDto> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow._machineProductStandards.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(MachineProductStandard), id);
            return _mapper.Map<MachineProductStandardDto>(entity);
        }

        public async Task<IEnumerable<MachineProductStandardDto>> GetByMachineIdAsync(int cuttingMachineId, CancellationToken ct = default)
        {
            _ = await _uow._cuttingMachines.GetByIdAsync(cuttingMachineId, ct)
                ?? throw new NotFoundException(nameof(CuttingMachine), cuttingMachineId);

            var list = await _uow._machineProductStandards.GetByMachineIdAsync(cuttingMachineId, ct);
            return _mapper.Map<IEnumerable<MachineProductStandardDto>>(list);
        }

        public async Task<IEnumerable<MachineProductStandardDto>> GetByProductIdAsync(int productId, CancellationToken ct = default)
        {
            _ = await _uow._products.GetByIdAsync(productId, ct)
                ?? throw new NotFoundException(nameof(Product), productId);

            var list = await _uow._machineProductStandards.GetByProductIdAsync(productId, ct);
            return _mapper.Map<IEnumerable<MachineProductStandardDto>>(list);
        }

        public async Task<MachineProductStandardDto> CreateAsync(CreateMachineProductStandardRequest request, CancellationToken ct = default)
        {

            var machine = await _uow._cuttingMachines.GetByIdAsync(request.CuttingMachineId, ct)
                ?? throw new NotFoundException(nameof(CuttingMachine), request.CuttingMachineId);

            var product = await _uow._products.GetByIdAsync(request.ProductId, ct)
                ?? throw new NotFoundException(nameof(Product), request.ProductId);

            if (!machine.IsActive)
                throw new BussinessRuleException("La máquina está inactiva.");
            if (!product.IsActive)
                throw new BussinessRuleException("El producto está inactivo.");

            if (await _uow._machineProductStandards.GetByMachineAndProductAsync(
                    request.CuttingMachineId, request.ProductId, ct) is not null)
                throw new BussinessRuleException("Ya existe un estándar para esta combinación de máquina y producto.");

            var entity = _mapper.Map<MachineProductStandard>(request);
            entity.CuttingMachine = machine;   // para que el DTO traiga los nombres
            entity.Product = product;

            await _uow._machineProductStandards.AddAsync(entity, ct);
            await _uow.SaveChanges(ct);

            return _mapper.Map<MachineProductStandardDto>(entity);
        }

        public async Task<MachineProductStandardDto> UpdateAsync(int id, UpdateMachineProductStandardRequest request, CancellationToken ct = default)
        {

            var entity = await _uow._machineProductStandards.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(MachineProductStandard), id);

            _mapper.Map(request, entity);
            _uow._machineProductStandards.Update(entity);
            await _uow.SaveChanges(ct);

            return _mapper.Map<MachineProductStandardDto>(entity);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow._machineProductStandards.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(MachineProductStandard), id);

            _uow._machineProductStandards.Remove(entity);
            await _uow.SaveChanges(ct);
        }
    }
}
