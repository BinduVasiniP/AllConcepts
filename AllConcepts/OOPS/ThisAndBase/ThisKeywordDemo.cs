using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.ThisAndBase
{
    class Employee
    {
        public string name;
        public int age;

        // Constructor with parameters
        public Employee(string name, int age)
        {
            // 'this' refers to the current object's variables
            this.name = name;
            this.age = age;
        }

        public void Show()
        {
            Console.WriteLine("Name: " + this.name);
            Console.WriteLine("Age: " + this.age);
        }
    }

    class ThisKeywordDemo
    {
        static void Main()
        {
            Employee emp = new Employee("Alice", 25);
            emp.Show();
        }
    }
}
