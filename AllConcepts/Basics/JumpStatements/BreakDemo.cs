using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.JumpStatements
{
    internal class BreakDemo
    {
        static void Main()
        {
            // -----------------------------------------
            // BREAK STATEMENT
            // -----------------------------------------
            // We stop the loop when i becomes 3

            for (int i = 1; i <= 5; i++)
            {
                if (i == 3)
                {
                    break;  // exit the loop
                }

                Console.WriteLine("Value: " + i);
            }

            Console.WriteLine("Loop stopped because i became 3");
        }
    }
}
