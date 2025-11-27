using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.StaticKeyword
{
    static class MathHelper
    {
        public static int Square(int x)
        {
            return x * x;
        }
    }

    class StaticClassDemo
    {
        static void Main()
        {
            // Direct call, no object created
            Console.WriteLine("Square of 5: " + MathHelper.Square(5));
        }
    }
}
