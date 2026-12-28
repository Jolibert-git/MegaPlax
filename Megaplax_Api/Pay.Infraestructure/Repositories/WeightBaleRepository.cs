using Microsoft.EntityFrameworkCore;
using Pay.Domain.Contracts;
using Pay.Domain.Entities;
using Pay.Persistnces.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Pay.Domain.Contracts.IWeightBaleRepository;

namespace Pay.Infraestructure.Repositories
{
    public class WeightBaleRepository : GenericRepository<WeightBale>, IWeightBaleRepository
    {
        public WeightBaleRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<List<WeightBale>> GetByCutterAsync(
            int cuttingMachineId, DateOnly date, Shift shift, CancellationToken ct = default)
            => await _dbSet.Include(w => w.Hours)
                           .Where(w => w.CuttingMachineId == cuttingMachineId
                                    && w.WeightDate == date
                                    && w.Shift == shift)
                           .OrderBy(w => w.StartHour)
                           .ToListAsync(ct);

        public async Task<IEnumerable<WeightBale>> GetFilteredAsync(
            DateOnly date, Shift? shift, int? cuttingMachineId, CancellationToken ct = default)
        {
            var query = _dbSet.AsNoTracking()
                              .Include(w => w.Hours)
                              .Where(w => w.WeightDate == date);

            if (shift.HasValue)
                query = query.Where(w => w.Shift == shift.Value);

            if (cuttingMachineId.HasValue)
                query = query.Where(w => w.CuttingMachineId == cuttingMachineId.Value);

            return await query.OrderBy(w => w.CuttingMachineId)
                              .ThenBy(w => w.StartHour)
                              .ToListAsync(ct);
        }

        /*
        public async Task<IEnumerable<WeightBaleHistoryItem>> GetHistoryAsync(CancellationToken ct = default)
            => await _dbSet.AsNoTracking()
                           .GroupBy(w => new
                           {
                               w.WeightDate,
                               w.Shift,
                               w.EmployeeId,
                               w.Employee.FirstName,
                               w.Employee.LastName
                           })
                           .Select(g => new WeightBaleHistoryItem(
                               g.Key.WeightDate,
                               g.Key.Shift,
                               g.Key.EmployeeId,
                               g.Key.FirstName + " " + g.Key.LastName,
                               g.Select(x => x.CuttingMachineId).Distinct().Count()))
                           .OrderByDescending(h => h.WeightDate)
                           .ThenByDescending(h => h.Shift)
                           .ToListAsync(ct);

        */

        

        public async Task<IEnumerable<WeightBaleHistoryItem>> GetHistoryAsync(
            CancellationToken ct = default)
        {
            // 1. Consultar SQL Server y obtener registros únicos.
            var records = await _dbSet
                .AsNoTracking()
                .Select(w => new
                {
                    w.WeightDate,
                    w.Shift,
                    w.EmployeeId,
                    EmployeeName = w.Employee.FirstName + " " + w.Employee.LastName,
                    w.CuttingMachineId
                })
                .Distinct()
                .ToListAsync(ct);

            // 2. Agrupar los registros en memoria.
            var history = records
                .GroupBy(w => new
                {
                    w.WeightDate,
                    w.Shift,
                    w.EmployeeId,
                    w.EmployeeName
                })
                .Select(g => new WeightBaleHistoryItem(
                    g.Key.WeightDate,
                    g.Key.Shift,
                    g.Key.EmployeeId,
                    g.Key.EmployeeName,
                    g.Count()
                ))
                .OrderByDescending(h => h.WeightDate)
                .ThenByDescending(h => h.Shift)
                .ToList();

            return history;
        }

        


        public Task AddRangeAsync(IEnumerable<WeightBale> entities, CancellationToken ct = default)
            => _dbSet.AddRangeAsync(entities, ct);

        public void RemoveRange(IEnumerable<WeightBale> entities)
            => _dbSet.RemoveRange(entities);
    }
}

