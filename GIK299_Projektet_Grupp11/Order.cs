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
        public DateTime OrderDate { get; set; }
        public TimeOnly OrderTime { get; set; }
        public TimeSpan Duration { get; set; }
        public bool EBikeAddition { get; set; }
        public string CustomerName { get; set; }
        public string AdditionalInfo { get; set; }

        public Order(Service serviceType, DateTime orderDate, TimeSpan duration, bool eBikeAddition, string customerName, string additionalInfo)
        {
            OrderIDCount++;
            OrderID = OrderIDCount;
            ServiceType = serviceType;
            OrderDate = orderDate;
            OrderTime = TimeOnly.FromDateTime(OrderDate);
            Duration = duration;
            EBikeAddition = eBikeAddition;
            CustomerName = customerName;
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
            decimal totalPrice = ServiceType.Cost;

            if (EBikeAddition)
            {
                totalPrice += 200;
            }

            Console.WriteLine($"Du har bokat {ServiceType.ServiceName}. {ServiceType.ShortDescription}\n- Datum: {OrderDate}.\n- Namn: {CustomerName}\n- Information: {AdditionalInfo}\n- Grundpris: {ServiceType.Cost} kronor.");
            
            if (EBikeAddition)
            {
                ServiceType.Cost += 200;
                Console.WriteLine("- Elcykeltillägg: 200 kronor.");
            }

            Console.WriteLine($"- Slutpris: {totalPrice} kronor.");
        }
    }
}
