using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task09.Pro3
{
    internal class PercentageDiscount : Discount
    {
        public readonly int Percentage;
        public PercentageDiscount(int percentage)
        {
            Percentage = percentage;
            Name = $"{percentage}% Discount";
        }
        public override decimal GetDiscount(decimal price, int quantity)
        {
            return price * quantity * (Percentage / 100);
        }
    }
}
