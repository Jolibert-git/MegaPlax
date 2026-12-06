using Pay.Domain.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Entities
{
    public class MachineProductStandard: IHasId
    {

        public int CuttingMachineId { get; set; } 
        public int ProductId { get; set; }
        public decimal StandardPoundsPerHour { get; set; }
        public DateTime CreatedAt { get; set; }

        public CuttingMachine CuttingMachine { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}

