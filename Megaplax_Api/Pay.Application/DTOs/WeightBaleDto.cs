using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.DTOs
{
    public class WeightBaleDto
    {
        public int Id { get; set; }
        public int CuttingMachineId { get; set; }
        public int EmployeeId { get; set; }
        public DateOnly WeightDate { get; set; }
        public string Shift { get; set; } = null!;
        public string ProductDescription { get; set; } = null!;
        public decimal StandardWeight { get; set; }
        public int StartHour { get; set; }
        public int EndHour { get; set; }
        public List<WeightBaleHourDto> Hours { get; set; } = new();
    }
}
