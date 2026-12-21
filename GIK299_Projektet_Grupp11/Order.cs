using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_Projektet_Grupp11
{
    public class Order
    {
        public int OrderID { get; set; }
        public Service ServiceType { get; set; }
        public double DateTime { get; set; }
        public Day DateDay { get; set; }
    }
}
