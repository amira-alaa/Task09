using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task09.Pro3
{
    internal class FlatDiscount : Discount
    {
        public readonly decimal FlatAmount;

        public FlatDiscount(decimal flatAmount)
        {
            FlatAmount = flatAmount;
            Name = $"{flatAmount}$ Discount";
        }
        public override decimal GetDiscount(decimal price, int quantity)
        {
            return FlatAmount * Math.Min(quantity, 1);
        }
    }
}
