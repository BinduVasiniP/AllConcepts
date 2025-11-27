using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.Methods
{
    internal class ReturnMethodDemo
    {
        static void Main()
        {
            int result = AddNumbers();  // method returns int
            Console.WriteLine("Sum is: " + result);
        }

        // -----------------------------------------
        // METHOD WITH RETURN VALUE
        // -----------------------------------------
        static int AddNumbers()
        {
            int a = 10;
            int b = 20;
            return a + b;  // returns 30
        }
    }
}
