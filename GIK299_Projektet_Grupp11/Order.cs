using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using Microsoft.VisualBasic.FileIO;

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

        public Order(Service serviceType, DateTime orderDate, TimeSpan duration, bool eBikeAddition,
            string customerName, string additionalInfo)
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

        public Order(string[] columns, List<Service> serviceList)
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
                var number = Convert.ToInt32(columns[1]); // Castar enum till int
                Status = (OrderStatus)number; // Castar int till enum vilket går
            }
            else
            {
                Status = OrderStatus.NotStarted;
            }
            // Service
            string serviceName = columns[2].Trim();
            Service? selectedService = null;

            foreach (Service service in serviceList)
            {
                if (service.ServiceName == serviceName)
                {
                    selectedService = service;
                    break;
                }
            }

            if (selectedService == null)
            {
                throw new FormatException($"Okänd tjänst: {serviceName}");
            }

            ServiceType = selectedService;
            
            //Time & Dates
            DateOnly date = DateOnly.ParseExact(columns[3], "yyyy-MM-dd");
            OrderTime = TimeOnly.Parse(columns[4]);
            OrderDate = date.ToDateTime(OrderTime);

            int minutes = int.Parse(columns[5]);
            Duration = TimeSpan.FromMinutes(minutes);
            
            // El cykel tillägg
            if (columns[6] != "")
            {
                EBikeAddition = bool.Parse(columns[6]);
            }
            else
            {
                EBikeAddition = false;
            }
            
            // Namn och info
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

            return result;
            */

            string statusText = "";
            if (Status == OrderStatus.NotStarted)
            {
                statusText = "Ej påbörjad";
            }
            else if (Status == OrderStatus.InProgress)
            {
                statusText = "Påbörjad";
            }
            else if (Status == OrderStatus.Completed)
            {
                statusText = "Avklarad";
            }
            else if (Status == OrderStatus.Cancelled)
            {
                statusText = "Avbruten";
            }

            return $"#{OrderID} - {CustomerName} - {ServiceType.ServiceName} - {OrderDate} - {statusText}";
        }

        public void WriteOrderInfo()
        {
            Console.WriteLine();
            Console.WriteLine($"Info för order #{OrderID} {CustomerName}:");
            
            if (Status == OrderStatus.NotStarted)
            {
                Console.WriteLine($"- Status: Ej påbörjad");
            }
            else if (Status == OrderStatus.InProgress)
            {
                Console.WriteLine($"- Status: Påbörjad");
            }
            else if (Status == OrderStatus.Completed)
            {
                Console.WriteLine($"- Status: Avklarad");
            }
            else if (Status == OrderStatus.Cancelled)
            {
                Console.WriteLine($"- Status: Avbruten");
            }
            
            if (EBikeAddition)
            {
                Console.WriteLine($"- Serivce: {ServiceType.ServiceName} + Elcykel Tillägg");
            }
            else
            {
                Console.WriteLine($"- Serivce: {ServiceType.ServiceName}");
            }
            Console.WriteLine($"- Datum: {OrderDate}");
            Console.WriteLine($"- Tidslängd: {Duration}");
            Console.WriteLine($"- Information: {AdditionalInfo}");
        }

        public void ConfirmBooking()
        {
            Console.WriteLine(
                $"Du har bokat {ServiceType.ServiceName}. {ServiceType.ShortDescription}\n- Datum: {OrderDate}.\n- Namn: {CustomerName}\n- Information: {AdditionalInfo}\n- Grundpris: {ServiceType.Cost} kronor.");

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