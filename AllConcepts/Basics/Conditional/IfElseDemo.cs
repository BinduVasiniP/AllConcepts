using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.Conditional
{
    class IfElseDemo
    {
        static void Main()
        {
            // -----------------------------------------
            // SIMPLE IF
            // -----------------------------------------
            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            if (age >= 18)  // condition
            {
                Console.WriteLine("You are an adult.");
            }

            // -----------------------------------------
            // IF - ELSE
            // -----------------------------------------
            Console.Write("Enter your score: ");
            int score = Convert.ToInt32(Console.ReadLine());

            if (score >= 50)
            {
                Console.WriteLine("You passed.");
            }
            else
            {
                Console.WriteLine("You failed.");
            }

            // -----------------------------------------
            // IF - ELSE IF - ELSE LADDER
            // -----------------------------------------
            Console.Write("Enter marks (0-100): ");
            int marks = Convert.ToInt32(Console.ReadLine());

            if (marks >= 90)
            {
                Console.WriteLine("Grade: A");
            }
            else if (marks >= 75)
            {
                Console.WriteLine("Grade: B");
            }
            else if (marks >= 50)
            {
                Console.WriteLine("Grade: C");
            }
            else
            {
                Console.WriteLine("Grade: F");
            }

            // -----------------------------------------
            // NESTED IF
            // -----------------------------------------
            Console.Write("Enter username: ");
            string user = Console.ReadLine();

            Console.Write("Enter password: ");
            string pass = Console.ReadLine();

            if (user == "admin")     // outer if
            {
                if (pass == "1234") // nested if
                {
                    Console.WriteLine("Login successful");
                }
                else
                {
                    Console.WriteLine("Incorrect password");
                }
            }
            else
            {
                Console.WriteLine("Invalid username");
            }
        }
    }
}
