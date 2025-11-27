using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.Methods
{
    internal class ParameterMethodDemo
    {
        static void Main()
        {
            int result = Multiply(5, 4);  // passing parameters
            Console.WriteLine("Multiplication Result: " + result);
        }

        // -----------------------------------------
        // METHOD WITH PARAMETERS AND RETURN VALUE
        // -----------------------------------------
        static int Multiply(int a, int b)
        {
            return a * b;  // returns multiplication result
        }
    }
}
