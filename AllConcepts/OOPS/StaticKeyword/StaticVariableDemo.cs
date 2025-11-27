using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.StaticKeyword
{
    class Counter
    {
        public static int count = 0;   // static variable (shared)

        public Counter()
        {
            count++;   // increases for every object
        }
    }

    class StaticVariableDemo
    {
        static void Main()
        {
            Counter c1 = new Counter();
            Counter c2 = new Counter();
            Counter c3 = new Counter();

            // All objects share the same static variable
            Console.WriteLine("Number of objects created: " + Counter.count);
        }
    }
}
