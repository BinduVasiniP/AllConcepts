using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.JumpStatements
{
    internal class ReturnDemo
    {
        static void Main()
        {
            Console.WriteLine("Program Started");

            ShowMessage();   // call method

            Console.WriteLine("Program Ended");
            // this will NOT run if return is before in the method
        }

        static void ShowMessage()
        {
            Console.WriteLine("Inside Method");

            return;  // exit the method immediately

            // Anything written below this is unreachable
            // Console.WriteLine("This will never run");
        }
    }
}
