using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_Projektet_Grupp11
{
    public class Service
    {
        public string ServiceName { get; set; }
        public decimal Cost { get; set; }
        public int Duration { get; set; }
        public string Description { get; set; }


        public Service(string service, decimal cost, int duration, string descripton )
        {
            ServiceName = service;
            Cost = cost;
            Duration = duration;
            Description = descripton;
        }
    }
}
