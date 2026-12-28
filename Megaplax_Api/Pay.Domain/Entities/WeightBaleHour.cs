using Pay.Domain.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Entities
{
    public class WeightBaleHour : IHasId
    {
        public int WeightBaleId { get; set; }
        public int HourNumber { get; set; }             // 1..12
        public decimal Weight { get; set; }
        public int? BaleNumber { get; set; }            // el "N.º" del fardo

        public WeightBale WeightBale { get; set; } = null!;       // el "N.º" de la imagen

    }
}
