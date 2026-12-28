using Pay.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request
{
    public class SaveCutterWeightsRequest
    {
        public int CuttingMachineId { get; set; }
        public int EmployeeId { get; set; }             // luego saldrá del JWT
        public DateOnly WeightDate { get; set; }
        public Shift Shift { get; set; }
        public List<WeightBaleLineRequest> Lines { get; set; } = new();
    }
}
