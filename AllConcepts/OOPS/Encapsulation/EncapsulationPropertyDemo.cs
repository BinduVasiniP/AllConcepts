using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Encapsulation
{
    class Student
    {
        private int age;  // private variable

        // Property: helps to read/write the field with validation
        public int Age
        {
            get { return age; }            // read
            set
            {
                if (value > 0 && value < 120)
                    age = value;           // write
                else
                    Console.WriteLine("Invalid age!");
            }
        }
    }

    class EncapsulationPropertyDemo
    {
        static void Main()
        {
            Student s = new Student();

            s.Age = 25;  // calls set
            Console.WriteLine("Age: " + s.Age);  // calls get
        }
    }
}
