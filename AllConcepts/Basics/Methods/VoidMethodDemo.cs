using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.Methods
{
    internal class VoidMethodDemo
    {
        static void Main()
        {
            // Calling the method
            GreetUser();
        }

        // -----------------------------------------
        // VOID METHOD (no return value)
        // -----------------------------------------
        static void GreetUser()
        {
            Console.WriteLine("Hello! Welcome to C# learning.");
        }
    }
}
