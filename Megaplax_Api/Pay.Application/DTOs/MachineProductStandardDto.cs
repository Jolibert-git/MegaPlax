using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.DTOs
{
    public record MachineProductStandardDto
    {

        public int MachineProductStandardId { get; set; }
        public int CuttingMachineId { get; set; }
        public string? MachineName { get; set; }
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public decimal StandardPoundsPerHour { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
