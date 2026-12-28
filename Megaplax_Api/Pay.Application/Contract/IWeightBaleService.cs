using Pay.Application.DTOs;
using Pay.Application.Request;
using Pay.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Contract
{
    public interface IWeightBaleService
    {
        Task<IEnumerable<WeightBaleDto>> GetFilteredAsync(
            DateOnly date, Shift? shift, int? cuttingMachineId, CancellationToken ct = default);

        Task<IEnumerable<WeightBaleHistoryDto>> GetHistoryAsync(CancellationToken ct = default);

        Task<IEnumerable<WeightBaleDto>> SaveCutterAsync(
            SaveCutterWeightsRequest request, CancellationToken ct = default);

        Task DeleteCutterAsync(
            int cuttingMachineId, DateOnly date, Shift shift, CancellationToken ct = default);
    }
}
