using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.StaticKeyword
{
    class Calculator
    {
        public static int Add(int a, int b)   // static method
        {
            return a + b;
        }
    }

    class StaticMethodDemo
    {
        static void Main()
        {
            // Directly call static method using class name
            int result = Calculator.Add(10, 20);

            Console.WriteLine("Result: " + result);
        }
    }
}
