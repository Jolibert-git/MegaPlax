using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.DTOs
{
    public class WeightBaleHistoryDto
    {
        public DateOnly WeightDate { get; set; }
        public string Shift { get; set; } = null!;
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = null!;
        public int MachinesCount { get; set; }
    }
}
