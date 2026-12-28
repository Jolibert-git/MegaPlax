using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request
{
    public class LoginRequest
    {
        public string EmployeeCode { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
