using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TCCRM
{
    public static class AppContext
    {
        public static LoggedInMember LoggedInMember { get; set; }

        public static LoggedInMember LoggedInAdmin { get; set; }
    }
}
