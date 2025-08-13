using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task09.Pro3
{
    internal class BuyOneGetOneDiscount : Discount
    {
        public BuyOneGetOneDiscount()
        {
            Name = "Buy One Get One";
        }
        public override decimal GetDiscount(decimal price, int quantity)
        {

            if (quantity > 1) return (price / 2) * (quantity / 2);
            else return 0;
        }
    }
}
