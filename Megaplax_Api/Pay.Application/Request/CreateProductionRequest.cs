using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request
{
    public class CreateProductionRequest 
    {

        public int OperatorId { get; set; }

        public int CuttingMachineId { get; set; }

        public int ProductId { get; set; }

        public DateOnly ProductionDate { get; set; }

        public string? ShiftCode { get; set; }

        public int PlanneBales { get; set; }

        public int ActualBales { get; set; }

        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }

      
        public string? Notes { get; set; }

    }
}
