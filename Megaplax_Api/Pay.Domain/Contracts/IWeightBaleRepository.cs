using Pay.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Contracts
{
    public interface IWeightBaleRepository: IGenericRepository<WeightBale>
    {
        public record WeightBaleHistoryItem(
        DateOnly WeightDate,
        Shift Shift,
        int EmployeeId,
        string EmployeeName,
        int MachinesCount);


        // Con seguimiento y con horas: para reemplazar o eliminar
        Task<List<WeightBale>> GetByCutterAsync(
            int cuttingMachineId, DateOnly date, Shift shift, CancellationToken ct = default);

        // Solo lectura, con horas
        Task<IEnumerable<WeightBale>> GetFilteredAsync(
            DateOnly date, Shift? shift, int? cuttingMachineId, CancellationToken ct = default);

        // Un renglón por fecha, turno y empleado
        Task<IEnumerable<WeightBaleHistoryItem>> GetHistoryAsync(CancellationToken ct = default);

        Task AddRangeAsync(IEnumerable<WeightBale> entities, CancellationToken ct = default);
        void RemoveRange(IEnumerable<WeightBale> entities);
    }
}
