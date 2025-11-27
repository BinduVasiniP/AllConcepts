using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.StringBuilder
{
    class StringBuilderBasicDemo
    {
        private static void Main()
        {
            // -----------------------------------------
            // BASIC STRINGBUILDER USAGE
            // -----------------------------------------

            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            sb.Append("Hello");      // add text
            sb.Append(" ");
            sb.Append("World");      // add more text

            Console.WriteLine("Output: " + sb.ToString());
        }
    }
}
