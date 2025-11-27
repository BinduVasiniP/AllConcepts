using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Constructors
{
    class Mobile
    {
        public string brand;
        public int price;

        // DEFAULT CONSTRUCTOR
        public Mobile()
        {
            brand = "Unknown";
            price = 0;
        }

        // PARAMETERIZED CONSTRUCTOR
        public Mobile(string mobileBrand, int mobilePrice)
        {
            brand = mobileBrand;
            price = mobilePrice;
        }

        public void Show()
        {
            Console.WriteLine("Brand: " + brand);
            Console.WriteLine("Price: " + price);
            Console.WriteLine();
        }
    }

    class ConstructorOverloadingDemo
    {
        static void Main()
        {
            // Using default constructor
            Mobile m1 = new Mobile();

            // Using parameterized constructor
            Mobile m2 = new Mobile("Samsung", 25000);
            Mobile m3 = new Mobile("Apple", 95000);

            m1.Show();
            m2.Show();
            m3.Show();
        }
    }
}
