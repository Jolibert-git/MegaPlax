using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request
{
    public class CreateUserRequest
    {
        public int EmployeeId { get; set; }
        public string Password { get; set; } = null!;
        public List<string> Roles { get; set; } = new();
    }
}
