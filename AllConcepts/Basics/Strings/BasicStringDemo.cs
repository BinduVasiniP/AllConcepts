using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.Strings
{
    internal class BasicStringDemo
    {
        static void Main()
        {
            // -----------------------------------------
            // BASIC STRING DECLARATION
            // -----------------------------------------
            string name = "Alice";
            string city = "Hyderabad";

            // Printing strings
            Console.WriteLine("Name: " + name);
            Console.WriteLine("City: " + city);

            // String concatenation
            string message = name + " lives in " + city;
            Console.WriteLine("Message: " + message);

            // Escape characters
            string path = "C:\\Users\\Documents";   // backslash escape
            Console.WriteLine("Path: " + path);

            // New line and tab
            string formatted = "Hello\nWorld\t!";
            Console.WriteLine(formatted);
        }
    }
}
