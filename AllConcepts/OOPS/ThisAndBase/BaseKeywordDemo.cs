using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.ThisAndBase
{
    class Vehicle
    {
        public string brand;

        // Constructor of parent class
        public Vehicle(string brand)
        {
            this.brand = brand;
        }

        public void ShowBrand()
        {
            Console.WriteLine("Brand: " + brand);
        }
    }

    class Car : Vehicle   // Child class inherits from Vehicle
    {
        public string model;

        // 'base' is used to call parent constructor
        public Car(string brand, string model) : base(brand)
        {
            this.model = model;
        }

        public void ShowCar()
        {
            base.ShowBrand();  // calling parent method
            Console.WriteLine("Model: " + model);
        }
    }

    class BaseKeywordDemo
    {
        static void Main()
        {
            Car c = new Car("Toyota", "Innova");
            c.ShowCar();
        }
    }
}
