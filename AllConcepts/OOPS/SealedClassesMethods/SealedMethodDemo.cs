using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.SealedClassesMethods
{
    class Parent
    {
        public virtual void Display()
        {
            Console.WriteLine("Parent Display");
        }
    }

    class Child : Parent
    {
        // Overriding and sealing the method
        public sealed override void Display()
        {
            Console.WriteLine("Child Display (sealed)");
        }
    }

    // This class CANNOT override Display()
    class SubChild : Child
    {
        // ❌ ERROR: Display is sealed in Child
        // public override void Display() { }
    }

    class SealedMethodDemo
    {
        static void Main()
        {
            Parent p = new Child();
            p.Display();  // Calls sealed method
        }
    }
}
