using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Exceptions
{
    public class NotFoundException: AppException 
    {
        public NotFoundException(string recouse, object indentificator)
            : base($"{recouse} not found with indetificator {indentificator}", HttpStatusCode.NotFound)
        {
        }

        public NotFoundException(string message)
            : base(message, HttpStatusCode.NotFound)
        {
        }
    }
    
}
