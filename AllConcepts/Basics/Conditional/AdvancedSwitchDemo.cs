using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.Conditional
{
    internal class AdvancedSwitchDemo
    {
        static void Main()
        {
            // ----------------------------------------------
            // SWITCH EXPRESSION (Modern Syntax)
            // ----------------------------------------------
            Console.Write("Enter a number (1-7): ");
            int day = Convert.ToInt32(Console.ReadLine());

            // Using switch expression to determine weekday
            string dayName = day switch
            {
                1 => "Monday",
                2 => "Tuesday",
                3 => "Wednesday",
                4 => "Thursday",
                5 => "Friday",
                6 => "Saturday",
                7 => "Sunday",
                _ => "Invalid Day"   // default
            };

            Console.WriteLine("Day is: " + dayName);


            // ----------------------------------------------
            // PATTERN MATCHING — RANGE CHECKING
            // ----------------------------------------------
            Console.Write("\nEnter your marks (0–100): ");
            int marks = Convert.ToInt32(Console.ReadLine());

            // Switch expression for grading
            string grade = marks switch
            {
                >= 90 => "A Grade",
                >= 75 => "B Grade",
                >= 50 => "C Grade",
                _ => "F Grade"   // default
            };

            Console.WriteLine("Your grade: " + grade);


            // ----------------------------------------------
            // PATTERN MATCHING — TYPE CHECKING
            // ----------------------------------------------
            object value = "Hello World";   // you can change this to int or bool

            string typeResult = value switch
            {
                int => "The value is an Integer",
                string => "The value is a String",
                bool => "The value is a Boolean",
                _ => "Unknown Type"
            };

            Console.WriteLine("\nType check result: " + typeResult);


            // ----------------------------------------------
            // SWITCH WITH CONDITIONS (when clause)
            // ----------------------------------------------
            Console.Write("\nEnter a number: ");
            int num = Convert.ToInt32(Console.ReadLine());

            string numberInfo = num switch
            {
                > 0 and < 10 => "Number is between 1 and 9",
                >= 10 => "Number is 10 or larger",
                < 0 => "Number is negative",
                _ => "Number is zero"
            };

            Console.WriteLine("Number Info: " + numberInfo);
        }
    }
}
