using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Inheritance
{
    class Vehicle   // Parent class
    {
        public void Start()
        {
            Console.WriteLine("Vehicle started...");
        }
    }

    class Car : Vehicle    // Child 1
    {
        public void CarDetails()
        {
            Console.WriteLine("This is a Car");
        }
    }

    class Bike : Vehicle   // Child 2
    {
        public void BikeDetails()
        {
            Console.WriteLine("This is a Bike");
        }
    }

    class HierarchicalInheritanceDemo
    {
        static void Main()
        {
            Car c = new Car();
            c.Start();
            c.CarDetails();

            Bike b = new Bike();
            b.Start();
            b.BikeDetails();
        }
    }
}
