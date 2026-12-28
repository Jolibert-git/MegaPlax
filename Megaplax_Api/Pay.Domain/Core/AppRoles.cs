using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Domain.Core
{
    public static class AppRoles
    {
        public const string Admin = "Admin";
        public const string Supervisor = "Supervisor";
        public const string Annotator = "Annotator";
        public const string DataEntry = "DataEntry";

        public static readonly string[] All = { Admin, Supervisor, Annotator, DataEntry };
    }
}
