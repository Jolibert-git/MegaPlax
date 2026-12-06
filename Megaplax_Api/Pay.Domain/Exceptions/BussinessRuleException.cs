using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Exceptions
{
    public class BussinessRuleException : AppException
    {
        public BussinessRuleException(string massege)
            : base(massege, HttpStatusCode.UnprocessableEntity)
        {
        }
    }
}
