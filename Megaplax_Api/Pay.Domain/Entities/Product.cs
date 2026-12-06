using Pay.Domain.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Entities
{
    public class Product: IHasId
    { 
        public string ProductCode { get; set; } = null!; 
        public string ProductName { get; set; } = null!; 
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }


        // Navegación
        public ICollection<MachineProductStandard> MachineStandards { get; set; } = new List<MachineProductStandard>();
        public ICollection<Production> Productions { get; set; } = new List<Production>();
    }
}

