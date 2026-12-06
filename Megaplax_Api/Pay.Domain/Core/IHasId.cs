using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Core
{
    public abstract class IHasId
    {
        public int Id { get; set; }
    }
}
