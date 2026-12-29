using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_Projektet_Grupp11
{
    public class Order
    {
        static int OrderIDCount = 0;
        public int OrderID { get; set; }
        public Service ServiceType { get; set; }
        public TimeOnly OrderTime { get; set; }
        public DateTime OrderDate { get; set; }
        public TimeSpan Duration { get; set; }
        public bool EBikeAddition { get; set; }
        public string AdditionalInfo { get; set; }

        public Order(Service serviceType, DateTime orderDate, TimeSpan duration, bool eBikeAddition, string additionalInfo)
        {
            OrderIDCount++;
            OrderID = OrderIDCount;
            ServiceType = serviceType;
            OrderDate = orderDate;
            OrderTime = TimeOnly.FromDateTime(OrderDate);
            Duration = duration;
            EBikeAddition = eBikeAddition;
            AdditionalInfo = additionalInfo;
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

        public void ConfirmBooking()
        {
            Console.WriteLine($"Du har bokat {ServiceType.ServiceName}. {ServiceType.ShortDescription}\n- Datum: {OrderDate}.\n- Pris: {ServiceType.Cost} kronor.");
        }
    }
}
