using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request
{
    public class CreateMachineProductStandardRequest
    {

        public int CuttingMachineId { get; set; }

        public int ProductId { get; set; }

        public decimal StandardPoundsPerHour { get; set; }
    }
}
