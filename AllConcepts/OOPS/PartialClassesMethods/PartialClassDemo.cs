using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.PartialClassesMethods
{
    // -----------------------------------------
    // PART 1 OF THE CLASS
    // -----------------------------------------
    partial class Person
    {
        public string name;

        public void ShowName()
        {
            Console.WriteLine("Name: " + name);
        }
    }

    // -----------------------------------------
    // PART 2 OF THE SAME CLASS
    // -----------------------------------------
    partial class Person
    {
        public int age;

        public void ShowAge()
        {
            Console.WriteLine("Age: " + age);
        }
    }

    class PartialClassDemo
    {
        static void Main()
        {
            Person p = new Person();
            p.name = "Alice";
            p.age = 22;

            p.ShowName();
            p.ShowAge();
        }
    }
}
