using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_Projektet_Grupp11
{
    public class WarehouseItem
    {
        public int ArticleNumber { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Unit { get; set; }
        public decimal Price { get; set; }
        public int Amount { get; set;}
        public TimeOnly Time { get; set; }

        public WarehouseItem (int articleNumber, string name, string type, string unit, decimal price, int amount, TimeOnly time)
        {
            ArticleNumber = articleNumber;
            Name = name;
            Type = type;
            Unit = unit;
            Price = price;
            Amount = amount;
            Time = time;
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
