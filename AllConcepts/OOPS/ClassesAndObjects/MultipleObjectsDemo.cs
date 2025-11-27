using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.ClassesAndObjects
{
    class Mobile
    {
        public string brand;
        public int price;

        public void Display()
        {
            Console.WriteLine("Brand: " + brand);
            Console.WriteLine("Price: " + price);
            Console.WriteLine();
        }
    }

    class MultipleObjectsDemo
    {
        static void Main()
        {
            // -----------------------------------------
            // FIRST OBJECT
            // -----------------------------------------
            Mobile m1 = new Mobile();
            m1.brand = "Samsung";
            m1.price = 25000;

            // -----------------------------------------
            // SECOND OBJECT
            // -----------------------------------------
            Mobile m2 = new Mobile();
            m2.brand = "Apple";
            m2.price = 90000;

            // Display both objects
            m1.Display();
            m2.Display();
        }
    }
}
