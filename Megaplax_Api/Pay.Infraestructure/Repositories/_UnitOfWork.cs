using Microsoft.EntityFrameworkCore.Storage;
using Pay.Domain.Contracts;
using Pay.Persistnces.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Infraestructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        public readonly ApplicationDbContext _context;

        public IEmployeeRepository _employees { get; }
        public IWeightBaleRepository _weightBales { get; }

        public IDbContextTransaction? _transaction;

        public IOperatorRepository _operators { get;  }
        public ICuttingMachineRepository _cuttingMachines { get; }
        public IProductRepository _products { get; }
        public IMachineProductStandardRepository _machineProductStandards { get; }
        public IProductionRepository _productions { get; }
        public IEfficiencyRepository _efficiencies { get; }

        public UnitOfWork(
                           ApplicationDbContext context,
                           IEmployeeRepository employees,
                           IWeightBaleRepository weightBales,
                           IOperatorRepository operators,
                           ICuttingMachineRepository cuttingMachines,
                           IProductRepository products,
                           IMachineProductStandardRepository machineProductStandards,
                           IProductionRepository productions,
                           IEfficiencyRepository efficiencies
                          )
        {
            _context = context;
            _employees = employees;
            _weightBales = weightBales;
            _operators = operators;
            _cuttingMachines = cuttingMachines;
            _products = products;
            _machineProductStandards = machineProductStandards;
            _productions = productions;
            _efficiencies = efficiencies;
        }

        public async Task SaveChanges(CancellationToken ct = default)
           => await _context.SaveChangesAsync(ct);

        public async Task BeginTransaccion(CancellationToken ct = default)
            => _transaction = await _context.Database.BeginTransactionAsync(ct);

        public async Task CommitTransation(CancellationToken ct = default)
        {
            if (_transaction is null) return;
            await _transaction.CommitAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        public async Task RollBack(CancellationToken ct)
        {
            if (_transaction is null) return;
            await _transaction.RollbackAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }
}
