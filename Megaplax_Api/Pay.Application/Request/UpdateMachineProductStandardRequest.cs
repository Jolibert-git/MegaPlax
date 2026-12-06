using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request
{
    public class UpdateMachineProductStandardRequest
    {
        public decimal StandardPoundsPerHour { get; set; }
    }
}
