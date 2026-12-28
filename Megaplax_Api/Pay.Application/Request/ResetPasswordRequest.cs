using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request
{
    public class ResetPasswordRequest
    {
        public string NewPassword { get; set; } = null!;
    }
}
