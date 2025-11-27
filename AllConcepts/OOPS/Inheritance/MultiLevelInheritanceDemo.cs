using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Inheritance
{
    class GrandParent
    {
        public void ShowGrandParent()
        {
            Console.WriteLine("This is GrandParent");
        }
    }

    class Parent : GrandParent
    {
        public void ShowParent()
        {
            Console.WriteLine("This is Parent");
        }
    }

    class Child : Parent
    {
        public void ShowChild()
        {
            Console.WriteLine("This is Child");
        }
    }

    class MultiLevelInheritanceDemo
    {
        static void Main()
        {
            Child c = new Child();
            c.ShowGrandParent();   // from GrandParent
            c.ShowParent();        // from Parent
            c.ShowChild();         // child class method
        }
    }
}
