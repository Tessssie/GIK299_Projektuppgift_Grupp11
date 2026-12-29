using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_Projektet_Grupp11
{
    public class Service
    {
        public string ServiceName { get; set; }
        public decimal Cost { get; set; }
        public TimeSpan Duration { get; set; }
        public string Description { get; set; }
        public string ShortDescription { get; set; }
        public static int BasicTime = 30;
        public static int StandardTime = 60;
        public static int PremiumTime = 90;
        public static int EBikeTime = 30;

        public Service(string service, decimal cost, TimeSpan duration, string descripton, string shortDescription)
        {
            ServiceName = service;
            Cost = cost;
            Duration = duration;
            Description = descripton;
            ShortDescription = shortDescription;
        }

        public override string ToString()
        {
            string result = "";

            foreach (var property in GetType().GetProperties())
            {
                result += $"{property.Name}: {property.GetValue(this)}\n";
            }

            return result;
        }
    }
}
