using Pay.Domain.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Entities
{

    public class Efficiency: IHasId
    {

        public int ProductionId { get; set; }
        public DateTime CalculatedAt { get; set; }

        // Navegación
        public Production Production { get; set; } = null!;
    }
}

