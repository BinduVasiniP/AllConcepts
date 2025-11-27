using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Polymorphism
{
    class Calculator
    {
        // Normal overload
        public int Add(int a, int b)
        {
            return a + b;
        }

        // Overload with params
        public int Add(params int[] numbers)
        {
            int sum = 0;
            foreach (int n in numbers)
            {
                sum += n;
            }
            return sum;
        }
    }

    class ParamsOverloadingDemo
    {
        static void Main()
        {
            Calculator calc = new Calculator();

            Console.WriteLine(calc.Add(10, 20));          // uses first method
            Console.WriteLine(calc.Add(5, 5, 10, 20));    // uses params method
        }
    }
}
