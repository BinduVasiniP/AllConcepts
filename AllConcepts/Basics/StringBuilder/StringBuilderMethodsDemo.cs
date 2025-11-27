using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.StringBuilder
{
    internal class StringBuilderMethodsDemo
    {
        static void Main()
        {
            // -----------------------------------------
            // STRINGBUILDER METHODS DEMO
            // -----------------------------------------

            System.Text.StringBuilder sb = new System.Text.StringBuilder("Welcome");

            // Append
            sb.Append(" to C#");

            // Insert at index
            sb.Insert(0, "Hello! ");  // Insert at start

            // Replace
            sb.Replace("C#", "DotNet");

            // Remove (starting index, length)
            sb.Remove(0, 6);   // remove "Hello!"

            // Convert to normal string
            string finalText = sb.ToString();

            Console.WriteLine("Final Text: " + finalText);
        }
    }
}
