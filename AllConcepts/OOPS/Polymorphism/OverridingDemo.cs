using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Polymorphism
{
    class Animal
    {
        // Virtual method (can be overridden in child)
        public virtual void Sound()
        {
            Console.WriteLine("Animal makes a sound");
        }
    }

    class Dog : Animal
    {
        // Override the parent method
        public override void Sound()
        {
            Console.WriteLine("Dog barks");
        }
    }

    class Cat : Animal
    {
        // Override parent method
        public override void Sound()
        {
            Console.WriteLine("Cat meows");
        }
    }

    class OverridingDemo
    {
        static void Main()
        {
            Animal a;

            a = new Dog();
            a.Sound();   // Dog's Sound()

            a = new Cat();
            a.Sound();   // Cat's Sound()
        }
    }
}
