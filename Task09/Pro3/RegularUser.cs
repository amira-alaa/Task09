using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task09.Pro3
{
    internal class RegularUser : User
    {
        public RegularUser(string name)
        {
            Name = "Regular";
        }
        public override Discount GetDiscount()
        {
            return new PercentageDiscount(5);
            
        }
    }
}
