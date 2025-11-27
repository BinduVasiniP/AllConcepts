using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Encapsulation
{
    class Employee
    {
        // Auto-Properties (C# creates the private field internally)
        public string Name { get; set; }
        public int Salary { get; set; }
    }

    class AutoPropertyDemo
    {
        static void Main()
        {
            Employee e = new Employee();

            e.Name = "Alice";      // automatically stored internally
            e.Salary = 50000;

            Console.WriteLine("Name: " + e.Name);
            Console.WriteLine("Salary: " + e.Salary);
        }
    }
}
