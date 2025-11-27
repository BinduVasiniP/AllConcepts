using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.StringBuilder
{
    internal class StringVsStringBuilderDemo
    {
        static void Main()
        {
            // -----------------------------------------
            // STRING (Immutable)
            // -----------------------------------------
            string str = "Hello";
            str += " World";  // Creates NEW string in memory

            Console.WriteLine("String Result: " + str);


            // -----------------------------------------
            // STRINGBUILDER (Mutable)
            // -----------------------------------------
            System.Text.StringBuilder sb = new System.Text.StringBuilder("Hello");
            sb.Append(" World");  // Modifies existing object

            Console.WriteLine("StringBuilder Result: " + sb.ToString());
        }
    }
}
