using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request
{
    public class WeightBaleLineRequest
    {
        public string ProductDescription { get; set; } = null!;
        public decimal StandardWeight { get; set; }
        public int StartHour { get; set; }
        public int EndHour { get; set; }
        public List<WeightBaleHourRequest> Hours { get; set; } = new();
    }
}
