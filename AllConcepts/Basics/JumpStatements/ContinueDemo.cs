using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.JumpStatements
{
    internal class ContinueDemo
    {
        static void Main()
        {
            // -----------------------------------------
            // CONTINUE STATEMENT
            // -----------------------------------------
            // Skip printing the number 3

            for (int i = 1; i <= 5; i++)
            {
                if (i == 3)
                {
                    continue;  // skip this iteration
                }

                Console.WriteLine("Value: " + i);
            }
        }
    }
}
