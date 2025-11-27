using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.ClassesAndObjects
{
    class Student
    {
        // Fields (variables inside class)
        public string name;
        public int age;

        // Method
        public void ShowDetails()
        {
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Age: " + age);
        }
    }

    class ClassWithFieldsDemo
    {
        static void Main()
        {
            // -----------------------------------------
            // CREATE OBJECT AND ACCESS FIELDS
            // -----------------------------------------

            Student s1 = new Student();
            s1.name = "Alice";
            s1.age = 21;

            s1.ShowDetails();  // calling method
        }
    }
}
