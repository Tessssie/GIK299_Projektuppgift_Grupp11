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
        public TimeSpan Time { get; set; }

        public WarehouseItem(string[] rows, string[] columns)
        {
            //int articleNumber, string name, string type, string unit, decimal price, int amount, TimeOnly time
            if (columns[0] != "")
            {
            ArticleNumber = Convert.ToInt32(columns[0]);
            }
            else
            {
                Random random = new Random();
                ArticleNumber = random.Next(0, 10000000);
            }

            Name = columns[1];
            Type = columns[2];
            Unit = columns[3];

            if (columns[4] != "")
            {
                Price = Convert.ToDecimal(columns[4]);
            }
            else
            {
                Price = 0;
            }

            if (columns[5] != "")
            {
                Amount = Convert.ToInt32(columns[5]);
            }
            else
            {
                Amount = 0;
            }

            if (columns[6] != "")
            {
                Time = TimeSpan.Parse(columns[6]);
            }
            else
            {
                Time = TimeSpan.FromMinutes(0);
            }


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
