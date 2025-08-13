using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task09.Pro2
{
    internal abstract class Maths
    {
        public int Add(int x, int y)
        {
            return x + y;
        }
        public int Subtract(int x, int y) { return x - y; }
        public int Multiply(int x, int y) { return x * y; }

        public int Divide(int x, int y) {return x / y; }
    }
}
