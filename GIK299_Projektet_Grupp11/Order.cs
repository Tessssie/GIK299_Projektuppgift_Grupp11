using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_Projektet_Grupp11
{
    public class Order
    {
        static int OrderIDCount = 0;
        public int OrderID { get; set; }
        public OrderStatus Status { get; set; }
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
            Status = OrderStatus.NotStarted;
            ServiceType = serviceType;
            OrderDate = orderDate;
            OrderTime = TimeOnly.FromDateTime(OrderDate);
            Duration = duration;
            EBikeAddition = eBikeAddition;
            CustomerName = customerName;
            AdditionalInfo = additionalInfo;
        }
        public Order(string[] rows, string[] columns)
        {
            OrderIDCount++;
            if (columns[0] != "")
            {
                OrderID = Convert.ToInt32(columns[0]);   
            }
            else
            {
                OrderID = OrderIDCount;
            }

            if (columns[1] != "")
            {
                var number = Convert.ToInt32(columns[1]);
                Status = (OrderStatus)number;
            }
            else
            {
                Status = OrderStatus.NotStarted;
            }

            ServiceType = columns[2];
            OrderDate = columns[3];
            OrderTime = columns[4];
            Duration = columns[5];
            EBikeAddition = columns[6];
            CustomerName = columns[7];
            AdditionalInfo = columns[8];
        }

        public override string ToString()
        {
            /* Skriver ut alla properties.
            string result = "";

            foreach (var property in GetType().GetProperties())
            {
                result += $"{property.Name}: {property.GetValue(this)}\n";
            }

            return result;1
            */

            return $"#{OrderID} - {CustomerName} - {ServiceType.ServiceName} - {OrderDate}";
        }

        public void ConfirmBooking()
        {
            Console.WriteLine($"Du har bokat {ServiceType.ServiceName}. {ServiceType.ShortDescription}\n- Datum: {OrderDate}.\n- Namn: {CustomerName}\n- Information: {AdditionalInfo}\n- Grundpris: {ServiceType.Cost} kronor.");
            
            decimal totalPrice = ServiceType.Cost;

            if (EBikeAddition)
            {
                totalPrice += 200;
                ServiceType.Cost += 200;
                Console.WriteLine("- Elcykeltillägg: 200 kronor.");
            }

            Console.WriteLine($"- Slutpris: {totalPrice} kronor.");
        }
    }
}
