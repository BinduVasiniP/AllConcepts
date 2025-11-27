using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.ClassesAndObjects
{
    class Car   // Class (blueprint)
    {
        public void Drive()   // Method inside class
        {
            Console.WriteLine("The car is driving...");
        }
    }

    class ClassObjectBasicDemo
    {
        static void Main()
        {
            // -----------------------------------------
            // CREATING AN OBJECT
            // -----------------------------------------

            Car myCar = new Car();  // object creation
            myCar.Drive();          // calling method
        }
    }
}
