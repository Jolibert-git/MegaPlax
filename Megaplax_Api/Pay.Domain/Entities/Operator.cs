using Pay.Domain.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Entities
{
    public class Operator: IHasId
    {
        public string EmployeeCode { get; set; } = null!;
        public string FirstName { get; set; } = null!; 
        public string LastName { get; set; } = null!;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }


        // Navegación

        public ICollection<Production> Productions { get; set; } = new List<Production>();
    }

}

