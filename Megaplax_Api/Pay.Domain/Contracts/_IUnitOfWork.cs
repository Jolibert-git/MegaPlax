using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Contracts
{
    public interface IUnitOfWork 
    {
        IWeightBaleRepository _weightBales { get; }
        IOperatorRepository _operators { get; }
        ICuttingMachineRepository _cuttingMachines { get; }
        IProductRepository _products { get; }
        IMachineProductStandardRepository _machineProductStandards { get; }
        IProductionRepository _productions { get; }
        IEfficiencyRepository _efficiencies { get; }

        Task SaveChanges(CancellationToken ct = default);

        Task BeginTransaccion(CancellationToken ct = default);
        Task CommitTransation(CancellationToken ct = default);
        Task RollBack(CancellationToken ct);
    }
}
