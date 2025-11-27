using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.Conditional
{
    internal class SwitchDemo
    {
        static void Main()
        {
            // -----------------------------------------
            // SWITCH WITH INTEGER
            // -----------------------------------------
            Console.Write("Enter a number (1-7) for day: ");
            int day = Convert.ToInt32(Console.ReadLine());

            switch (day)
            {
                case 1:
                    Console.WriteLine("Monday");
                    break;

                case 2:
                    Console.WriteLine("Tuesday");
                    break;

                case 3:
                    Console.WriteLine("Wednesday");
                    break;

                case 4:
                    Console.WriteLine("Thursday");
                    break;

                case 5:
                    Console.WriteLine("Friday");
                    break;

                case 6:
                    Console.WriteLine("Saturday");
                    break;

                case 7:
                    Console.WriteLine("Sunday");
                    break;

                default:
                    Console.WriteLine("Invalid day number");
                    break;
            }

            // -----------------------------------------
            // SWITCH WITH STRING
            // -----------------------------------------
            Console.Write("\nEnter your role (admin/user/guest): ");
            string role = Console.ReadLine();

            switch (role)
            {
                case "admin":
                    Console.WriteLine("Admin access granted");
                    break;

                case "user":
                    Console.WriteLine("User access granted");
                    break;

                case "guest":
                    Console.WriteLine("Guest access only");
                    break;

                default:
                    Console.WriteLine("Unknown role");
                    break;
            }
        }
    }
}
