using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request
{
    public class UpdateCuttingMachineRequest
    {
        public string MachineCode { get; set; } = null!;

        public string MachineName { get; set; } = null!;

        public bool IsActive { get; set; } = true;
    }
}
