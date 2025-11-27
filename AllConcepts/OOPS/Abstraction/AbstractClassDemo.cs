using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Abstraction
{
    abstract class Animal
    {
        // Abstract method (no body)
        public abstract void Sound();

        // Normal method (with body)
        public void Sleep()
        {
            Console.WriteLine("Animal is sleeping...");
        }
    }

    class Dog : Animal   // Child class MUST override
    {
        public override void Sound()
        {
            Console.WriteLine("Dog barks...");
        }
    }

    class AbstractClassDemo
    {
        static void Main()
        {
            Dog d = new Dog();
            d.Sound();   // overridden method
            d.Sleep();   // normal method from parent
        }
    }
}
