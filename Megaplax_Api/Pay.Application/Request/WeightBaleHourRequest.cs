using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request
{
    public class WeightBaleHourRequest
    {
        public int HourNumber { get; set; }
        public decimal Weight { get; set; }
        public int? BaleNumber { get; set; }
    }
}
