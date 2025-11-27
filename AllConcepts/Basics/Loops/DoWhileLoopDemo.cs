using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.Loops
{
    internal class DoWhileLoopDemo
    {
        static void Main()
        {
            // -----------------------------------------
            // DO-WHILE LOOP EXAMPLE
            // -----------------------------------------
            // This loop prints numbers from 1 to 5
            // It always runs at least once

            int k = 1;  // start value

            do
            {
                Console.WriteLine("Do-While Loop Value: " + k);
                k++;  // increment
            }
            while (k <= 5);  // condition checked AFTER execution
        }
    }
}
