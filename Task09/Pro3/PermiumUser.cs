using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task09.Pro3
{
    internal class PermiumUser : User
    {
        public PermiumUser(string name)
        {
            Name = name;
        }
        public override Discount GetDiscount()
        {
            return new FlatDiscount(50);
        }
    }
}
