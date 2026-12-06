using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Entities
{
    public class WeightBaleIHasId
    {
        public int CuttingMachineId { get; set; }       

        public DateOnly WeightDate { get; set; }

        // Se copian al momento de pesar, para que el historial no cambie
        // si luego editan el producto o el estándar
        public string ProductDescription { get; set; } = null!;
        public decimal StandardWeight { get; set; }

        public int StartHour { get; set; }              // hora en que empieza este tramo (1, 3, ...)
        public DateTime CreatedAt { get; set; }

        public CuttingMachine CuttingMachine { get; set; } = null!;
        public Product Product { get; set; } = null!;
        public ICollection<WeightBaleHour> Hours { get; set; } = new List<WeightBaleHour>();
    }

}
