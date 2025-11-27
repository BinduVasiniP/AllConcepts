using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.Loops
{
    internal class WhileLoopDemo
    {
        static void Main()
        {
            // -----------------------------------------
            // WHILE LOOP EXAMPLE
            // -----------------------------------------
            // Prints numbers from 1 to 5 using while loop

            int j = 1;  // initialization outside the loop

            while (j <= 5)   // condition checked first
            {
                Console.WriteLine("While Loop Value: " + j);
                j++;  // increment inside the loop
            }
        }
    }
}
