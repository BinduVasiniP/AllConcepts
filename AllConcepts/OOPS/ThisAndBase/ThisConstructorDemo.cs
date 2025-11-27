using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.ThisAndBase
{
    class Student
    {
        public string name;
        public int marks;

        // Default constructor
        public Student() : this("Unknown", 0)   // calling another constructor
        {
            // No extra code needed
        }

        // Parameterized constructor
        public Student(string name, int marks)
        {
            this.name = name;
            this.marks = marks;
        }

        public void Show()
        {
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Marks: " + marks);
        }
    }

    class ThisConstructorDemo
    {
        static void Main()
        {
            Student s1 = new Student();               // default → uses constructor chaining
            Student s2 = new Student("Bob", 90);       // parameterized

            s1.Show();
            s2.Show();
        }
    }
}
