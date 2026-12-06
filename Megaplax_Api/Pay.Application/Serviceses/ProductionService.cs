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
    public class ProductionService : IProductionService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public ProductionService(
            IUnitOfWork uow,
            IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<ProductionDto> GetByIdAsync(int id, CancellationToken ct)
        {
            var production = await _uow._productions.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(Production), id);

            return _mapper.Map<ProductionDto>(production);
        }

        public async Task<IEnumerable<ProductionDto>> GetByDateAsync(DateOnly date, CancellationToken ct = default)
        {
            var list = await _uow._productions.GetByDateAsync(date, ct);
            return _mapper.Map<IEnumerable<ProductionDto>>(list);
        }

        public async Task<IEnumerable<ProductionDto>> GetByDateRangeAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
        {
            if (from > to)
                throw new BadRequestException("La fecha 'from' no puede ser mayor que 'to'.");

            var list = await _uow._productions.GetByDateRangeAsync(from, to, ct);
            return _mapper.Map<IEnumerable<ProductionDto>>(list);
        }

        public async Task<IEnumerable<ProductionDto>> GetByOperatorIdAsync(int operatorId, CancellationToken ct = default)
        {
            _ = await _uow._operators.GetByIdAsync(operatorId, ct)
                ?? throw new NotFoundException(nameof(Operator), operatorId);

            var list = await _uow._productions.GetByOperatorIdAsync(operatorId, ct);
            return _mapper.Map<IEnumerable<ProductionDto>>(list);
        }

        public async Task<IEnumerable<ProductionDto>> GetByMachineIdAsync(int cuttingMachineId, CancellationToken ct = default)
        {
            _ = await _uow._cuttingMachines.GetByIdAsync(cuttingMachineId, ct)
                ?? throw new NotFoundException(nameof(CuttingMachine), cuttingMachineId);

            var list = await _uow._productions.GetByMachineIdAsync(cuttingMachineId, ct);
            return _mapper.Map<IEnumerable<ProductionDto>>(list);
        }

        public async Task<ProductionDto> CreateAsync(CreateProductionRequest request, CancellationToken ct = default)
        {
            await EnsureReferencesAreValidAsync(request.OperatorId, request.CuttingMachineId, request.ProductId, ct);

            var entity = _mapper.Map<Production>(request);
            await _uow._productions.AddAsync(entity, ct);
            await _uow.SaveChanges(ct);

            return _mapper.Map<ProductionDto>(entity);
        }

        public async Task<ProductionDto> UpdateAsync(int id, UpdateProductionRequest request, CancellationToken ct = default)
        {

            var entity = await _uow._productions.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(Production), id);

            await EnsureReferencesAreValidAsync(request.OperatorId, request.CuttingMachineId, request.ProductId, ct);

            _mapper.Map(request, entity);
            _uow._productions.Update(entity);
            await _uow.SaveChanges(ct);

            return _mapper.Map<ProductionDto>(entity);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow._productions.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(Production), id);

            if (await _uow._efficiencies.GetByProductionIdAsync(id, ct) is not null)
                throw new BussinessRuleException(
                    "No se puede eliminar una producción que ya tiene eficiencia calculada.");

            _uow._productions.Remove(entity);
            await _uow.SaveChanges(ct);
        }

        private async Task EnsureReferencesAreValidAsync(
            int operatorId, int machineId, int productId, CancellationToken ct)
        {
            var op = await _uow._operators.GetByIdAsync(operatorId, ct)
                ?? throw new NotFoundException(nameof(Operator), operatorId);
            var machine = await _uow._cuttingMachines.GetByIdAsync(machineId, ct)
                ?? throw new NotFoundException(nameof(CuttingMachine), machineId);
            var product = await _uow._products.GetByIdAsync(productId, ct)
                ?? throw new NotFoundException(nameof(Product), productId);

            if (!op.IsActive)
                throw new BussinessRuleException("El operador está inactivo.");
            if (!machine.IsActive)
                throw new BussinessRuleException("La máquina está inactiva.");
            if (!product.IsActive)
                throw new BussinessRuleException("El producto está inactivo.");

            if (await _uow._machineProductStandards.GetByMachineAndProductAsync(machineId, productId, ct) is null)
                throw new BussinessRuleException(
                    "No existe un estándar de producción para esta máquina y producto.");
        }

        public async Task<IEnumerable<int>> GetLastFiveDaysAsync(CancellationToken ct = default)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var from = today.AddDays(-5);   // hace 5 días
            var to = today.AddDays(-1);     // ayer (se excluye hoy)

            var totals = await _uow._productions.GetDailyTotalsAsync(from, to, ct);

            // Siempre devuelve 5 valores; los días sin producción cuentan como 0
            return Enumerable.Range(0, 5)
                             .Select(i => totals.GetValueOrDefault(from.AddDays(i), 0))
                             .Reverse()
                             .ToList();
        }
    }
}
