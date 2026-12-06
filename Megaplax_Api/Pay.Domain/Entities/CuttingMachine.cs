using Pay.Domain.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Entities
{
   
    public class CuttingMachine: IHasId
    {
        public string MachineCode { get; set; } = null!;
        public string MachineName { get; set; } = null!;
        public bool IsActive { get; set; } = true;

        // Navegación
        public ICollection<MachineProductStandard> ProductStandards { get; set; } = new List<MachineProductStandard>();
        public ICollection<Production> Productions { get; set; } = new List<Production>();
    }
}

