using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Constructors
{
    class Student
    {
        public string name;
        public int marks;

        // -----------------------------------------
        // PARAMETERIZED CONSTRUCTOR
        // -----------------------------------------
        public Student(string studentName, int studentMarks)
        {
            name = studentName;
            marks = studentMarks;
        }

        public void Show()
        {
            Console.WriteLine("Student Name: " + name);
            Console.WriteLine("Marks: " + marks);
        }
    }

    class ParameterizedConstructorDemo
    {
        static void Main()
        {
            Student s1 = new Student("Alice", 90);   // passing arguments
            Student s2 = new Student("Bob", 75);

            s1.Show();
            s2.Show();
        }
    }
}
