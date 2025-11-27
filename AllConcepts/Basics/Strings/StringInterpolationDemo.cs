using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.Strings
{
    internal class StringInterpolationDemo
    {
        static void Main()
        {
            // Variables
            string name = "Bob";
            int age = 28;
            string city = "Chennai";

            // -----------------------------------------
            // STRING INTERPOLATION — modern & clean way
            // -----------------------------------------
            string message = $"My name is {name}, I am {age} years old, and I live in {city}.";

            Console.WriteLine(message);

            // Interpolation with expressions
            Console.WriteLine($"Next year I will be {age + 1} years old.");

            // Formatting inside interpolation
            double salary = 45678.987;
            Console.WriteLine($"Salary (formatted): {salary:F2}");  // 2 decimal places
        }
    }
}
