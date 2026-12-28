using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Entities
{
    public class AppUser : IdentityUser<int>
    {
        public int EmployeeId { get; set; }

        public Employee Employee { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }
    }
}
