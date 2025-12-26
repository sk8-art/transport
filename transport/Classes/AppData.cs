using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using transport.Model;

namespace transport.Classes
{
    internal class AppData
    {
        public static TransportCompanyDBEntities2 db = new TransportCompanyDBEntities2();


        public static users CurrentUser { get; set; }
    }
}
