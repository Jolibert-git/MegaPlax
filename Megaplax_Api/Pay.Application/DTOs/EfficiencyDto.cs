using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.DTOs
{
    public class EfficiencyDto
    {
        public int EfficiencyId { get; set; }
        public int ProductionId { get; set; } 
        public DateTime CalculatedAt { get; set; }
    }
    

}
