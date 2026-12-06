using AutoMapper;
using Pay.Application.Contract;
using Pay.Application.DTOs;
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
    public class EfficiencyService : IEfficiencyService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public EfficiencyService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<EfficiencyDto> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow._efficiencies.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(Efficiency), id);
            return _mapper.Map<EfficiencyDto>(entity);
        }

        public async Task<EfficiencyDto> GetByProductionIdAsync(int productionId, CancellationToken ct = default)
        {
            var entity = await _uow._efficiencies.GetByProductionIdAsync(productionId, ct)
                ?? throw new NotFoundException(
                    $"No hay eficiencia registrada para la producción {productionId}.");
            return _mapper.Map<EfficiencyDto>(entity);
        }

        public async Task<IEnumerable<EfficiencyDto>> GetByDateRangeAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
        {
            if (from > to)
                throw new BadRequestException("La fecha 'from' no puede ser mayor que 'to'.");

            var list = await _uow._efficiencies.GetByDateRangeAsync(from, to, ct);
            return _mapper.Map<IEnumerable<EfficiencyDto>>(list);
        }

        public async Task<EfficiencyDto> RegisterAsync(int productionId, CancellationToken ct = default)
        {
            _ = await _uow._productions.GetByIdAsync(productionId, ct)
                ?? throw new NotFoundException(nameof(Production), productionId);

            if (await _uow._efficiencies.GetByProductionIdAsync(productionId, ct) is not null)
                throw new BussinessRuleException(
                    $"La producción {productionId} ya tiene una eficiencia registrada.");

            var entity = new Efficiency { ProductionId = productionId };

            await _uow._efficiencies.AddAsync(entity, ct);

            await _uow.SaveChanges(ct);

            return _mapper.Map<EfficiencyDto>(entity);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow._efficiencies.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(Efficiency), id);

            _uow._efficiencies.Remove(entity);
            await _uow.SaveChanges(ct);
        }
    }
}
