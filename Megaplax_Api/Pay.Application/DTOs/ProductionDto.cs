using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.DTOs
{
    public record ProductionDto
    {
        public int ProductionId { get; set; }
        public int OperatorId { get; set; }
        public int CuttingMachineId { get; set; }
        public int ProductId { get; set; }
        public DateOnly ProductionDate { get; set; }
        public string? ShiftCode { get; set; }
        public int PlanneBales { get; set; }
        public int ActualBales { get; set; }
        public decimal PlannedWeightLb { get; set; }
        public decimal ActualWeightLb { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
