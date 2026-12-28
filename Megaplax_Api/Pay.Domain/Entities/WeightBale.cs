using Pay.Domain.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Entities
{
    public class WeightBale: IHasId
    {
        public int CuttingMachineId { get; set; }
        public int EmployeeId { get; set; }             // quien pesó

        public DateOnly WeightDate { get; set; }
        public Shift Shift { get; set; }

        // Se escriben a mano y se guardan tal cual, para que el historial no cambie
        public string ProductDescription { get; set; } = null!;
        public decimal StandardWeight { get; set; }     // peso estándar del fardo

        public int StartHour { get; set; }              // 1..12
        public int EndHour { get; set; }                // StartHour..12

        public DateTime CreatedAt { get; set; }

        public CuttingMachine CuttingMachine { get; set; } = null!;


        public Employee Employee { get; set; } = null!;
        public ICollection<WeightBaleHour> Hours { get; set; } = new List<WeightBaleHour>();
    }

}
