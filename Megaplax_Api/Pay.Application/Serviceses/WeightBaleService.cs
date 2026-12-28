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
    public class WeightBaleService : IWeightBaleService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public WeightBaleService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<IEnumerable<WeightBaleDto>> GetFilteredAsync(
            DateOnly date, Shift? shift, int? cuttingMachineId, CancellationToken ct = default)
        {
            var list = await _uow._weightBales.GetFilteredAsync(date, shift, cuttingMachineId, ct);
            return _mapper.Map<IEnumerable<WeightBaleDto>>(list);
        }

        public async Task<IEnumerable<WeightBaleHistoryDto>> GetHistoryAsync(CancellationToken ct = default)
        {
            var list = await _uow._weightBales.GetHistoryAsync(ct);
            return list.Select(h => new WeightBaleHistoryDto
            {
                WeightDate = h.WeightDate,
                Shift = h.Shift.ToString(),
                EmployeeId = h.EmployeeId,
                EmployeeName = h.EmployeeName,
                MachinesCount = h.MachinesCount
            });
        }

        public async Task<IEnumerable<WeightBaleDto>> SaveCutterAsync(
            SaveCutterWeightsRequest request, CancellationToken ct = default)
        {
            var machine = await _uow._cuttingMachines.GetByIdAsync(request.CuttingMachineId, ct)
                ?? throw new NotFoundException(nameof(CuttingMachine), request.CuttingMachineId);

            if (!machine.IsActive)
                throw new BussinessRuleException($"La cortadora '{machine.MachineCode}' está inactiva.");

            // TODO: validar que el empleado exista y esté activo cuando exista IEmployeeRepository

            // Un producto nuevo debe empezar después de que termine el anterior
            var lines = request.Lines.OrderBy(l => l.StartHour).ToList();
            for (int i = 1; i < lines.Count; i++)
            {
                if (lines[i].StartHour <= lines[i - 1].EndHour)
                    throw new BussinessRuleException(
                        $"El producto '{lines[i].ProductDescription}' no puede empezar en la hora " +
                        $"{lines[i].StartHour}: el producto anterior termina en la hora {lines[i - 1].EndHour}.");
            }

            // Reemplaza lo que ya había para esta cortadora, fecha y turno
            var existing = await _uow._weightBales.GetByCutterAsync(
                request.CuttingMachineId, request.WeightDate, request.Shift, ct);
            _uow._weightBales.RemoveRange(existing);

            var now = DateTime.UtcNow;
            var entities = lines.Select(l => new WeightBale
            {
                CuttingMachineId = request.CuttingMachineId,
                EmployeeId = request.EmployeeId,
                WeightDate = request.WeightDate,
                Shift = request.Shift,
                ProductDescription = l.ProductDescription.Trim(),
                StandardWeight = l.StandardWeight,
                StartHour = l.StartHour,
                EndHour = l.EndHour,
                CreatedAt = now,
                Hours = l.Hours
                    .OrderBy(h => h.HourNumber)
                    .Select(h => new WeightBaleHour
                    {
                        HourNumber = h.HourNumber,
                        Weight = h.Weight,
                        BaleNumber = h.BaleNumber
                    })
                    .ToList()
            }).ToList();

            await _uow._weightBales.AddRangeAsync(entities, ct);
            await _uow.SaveChanges(ct);

            return _mapper.Map<IEnumerable<WeightBaleDto>>(entities);
        }

        public async Task DeleteCutterAsync(
            int cuttingMachineId, DateOnly date, Shift shift, CancellationToken ct = default)
        {
            var existing = await _uow._weightBales.GetByCutterAsync(cuttingMachineId, date, shift, ct);

            if (existing.Count == 0)
                throw new BussinessRuleException("No hay pesos registrados para esa cortadora, fecha y turno.");

            _uow._weightBales.RemoveRange(existing);
            await _uow.SaveChanges(ct);
        }
    }
}

