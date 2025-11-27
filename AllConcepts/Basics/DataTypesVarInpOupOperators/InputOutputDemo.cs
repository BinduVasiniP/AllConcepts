using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.DataTypesVarInpOupOperators
{
    class InputOutputDemo
    {
        static void Main()
        {
            // -----------------------------------------
            // OUTPUT SECTION
            // -----------------------------------------
            Console.WriteLine("=== Input & Output Demo ===");

            // -----------------------------------------
            // STRING INPUT
            // -----------------------------------------
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();  // Read input as string


            // -----------------------------------------
            // INT INPUT
            // -----------------------------------------
            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());  // Convert string → int


            // -----------------------------------------
            // DOUBLE INPUT
            // -----------------------------------------
            Console.Write("Enter your weight: ");
            double weight = Convert.ToDouble(Console.ReadLine());  // Convert string → double


            // -----------------------------------------
            // FLOAT INPUT
            // -----------------------------------------
            Console.Write("Enter your height: ");
            float height = float.Parse(Console.ReadLine());  // Convert string → float


            // -----------------------------------------
            // BOOLEAN INPUT
            // -----------------------------------------
            Console.Write("Are you a student? (true/false): ");
            bool isStudent = Convert.ToBoolean(Console.ReadLine());  // Convert string → bool


            // -----------------------------------------
            // OUTPUT RESULTS
            // -----------------------------------------
            Console.WriteLine("\n=== Output Details ===");
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Weight: " + weight);
            Console.WriteLine("Height: " + height);
            Console.WriteLine("Student: " + isStudent);
        }
    }
}
