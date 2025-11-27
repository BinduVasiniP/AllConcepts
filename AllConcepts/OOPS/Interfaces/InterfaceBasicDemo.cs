using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Interfaces
{
    using System;

    interface IAnimal
    {
        void Eat();     // abstract by default
        void Move();
    }

    class Dog : IAnimal
    {
        public void Eat()
        {
            Console.WriteLine("Dog eats food");
        }

        public void Move()
        {
            Console.WriteLine("Dog runs");
        }
    }

    class InterfaceBasicDemo
    {
        static void Main()
        {
            Dog d = new Dog();
            d.Eat();
            d.Move();
        }
    }
}
