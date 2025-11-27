using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.StaticKeyword
{
    class User
    {
        public static int count;

        // -----------------------------------------
        // STATIC CONSTRUCTOR
        // -----------------------------------------
        static User()
        {
            Console.WriteLine("Static Constructor Called");
            count = 100;   // initializing static variable
        }

        // Normal constructor
        public User()
        {
            Console.WriteLine("Normal Constructor Called");
            count++;
        }
    }

    class StaticConstructorDemo
    {
        static void Main()
        {
            // Access static member first → static constructor runs here
            Console.WriteLine("Initial Count: " + User.count);

            Console.WriteLine();

            // Creating objects → normal constructor runs
            User u1 = new User();
            User u2 = new User();
            User u3 = new User();

            Console.WriteLine("\nFinal Count: " + User.count);
        }
    }
}
