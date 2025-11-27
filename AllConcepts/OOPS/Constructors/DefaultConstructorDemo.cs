using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Constructors
{
    class Person
    {
        public string name;
        public int age;

        // -----------------------------------------
        // DEFAULT CONSTRUCTOR
        // -----------------------------------------
        public Person()
        {
            name = "John";
            age = 25;
        }

        public void Show()
        {
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Age: " + age);
        }
    }

    class DefaultConstructorDemo
    {
        static void Main()
        {
            Person p = new Person();  // constructor called automatically
            p.Show();
        }
    }
}
