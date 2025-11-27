using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Polymorphism
{
    class Calculator1
    {
        // Method 1
        public int Add(int a, int b)
        {
            return a + b;
        }

        // Method 2 (different number of parameters)
        public int Add(int a, int b, int c)
        {
            return a + b + c;
        }

        // Method 3 (different data type)
        public double Add(double a, double b)
        {
            return a + b;
        }
    }

    class OverloadingDemo
    {
        static void Main()
        {
            Calculator1 calc = new Calculator1();

            Console.WriteLine("Add (int, int): " + calc.Add(10, 20));
            Console.WriteLine("Add (int, int, int): " + calc.Add(10, 20, 30));
            Console.WriteLine("Add (double, double): " + calc.Add(5.5, 3.2));
        }
    }
}
