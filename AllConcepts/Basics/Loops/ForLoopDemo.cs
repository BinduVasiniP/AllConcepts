using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.Loops
{
    internal class ForLoopDemo
    {
        static void Main()
        {
            // -----------------------------------------
            // FOR LOOP EXAMPLE
            // -----------------------------------------
            // This loop prints numbers from 1 to 5

            for (int i = 1; i <= 5; i++)
            {
                // i starts at 1
                // runs until i <= 5
                // increases by 1 each time
                Console.WriteLine("For Loop Value: " + i);
            }
        }
    }
}
