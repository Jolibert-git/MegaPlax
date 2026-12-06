using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.DTOs
{
    public class CuttingMachineDto
    {
        public int CuttingMachineId { get; set; }
        public string MachineCode { get; set; } = null!;
        public string MachineName { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
