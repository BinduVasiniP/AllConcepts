using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Inheritance
{
    class Animal   // Parent class
    {
        public void Eat()
        {
            Console.WriteLine("Animal is eating...");
        }
    }

    class Dog : Animal   // Child class inherits from Animal
    {
        public void Bark()
        {
            Console.WriteLine("Dog is barking...");
        }
    }

    class SingleInheritanceDemo
    {
        static void Main()
        {
            Dog d = new Dog();
            d.Eat();   // inherited method
            d.Bark();  // child method
        }
    }
}
