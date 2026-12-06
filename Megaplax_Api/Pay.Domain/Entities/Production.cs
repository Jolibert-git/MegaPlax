using Pay.Domain.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Entities
{
    public class Production: IHasId
    {
 
        public int OperatorId { get; set; } 
        public int CuttingMachineId { get; set; } 
        public int ProductId { get; set; }

        public DateOnly ProductionDate { get; set; }

        //ShiftCode is in the Turn prodution: example turn A, B, C, D, E
        public string? ShiftCode { get; set; }
        //amount of bales waited
        public int PlannedBales { get; set; }
        //amount of bales produted 
        public int ActualBales { get; set; }
        

        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }


        // Navegación
        public Operator Operator { get; set; } = null!;
        public CuttingMachine CuttingMachine { get; set; } = null!;
        public Product Product { get; set; } = null!;
        public Efficiency? Efficiency { get; set; } // relación 1 a 1
    }
}

