using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Interfaces
{
    interface IEmployee
    {
        string Name { get; set; }     // property in interface
        int Salary { get; set; }
    }

    class Manager : IEmployee
    {
        public string Name { get; set; }
        public int Salary { get; set; }

        public void Show()
        {
            Console.WriteLine($"Name: {Name}, Salary: {Salary}");
        }
    }

    class InterfacePropertyDemo
    {
        static void Main()
        {
            Manager m = new Manager();
            m.Name = "Alice";
            m.Salary = 50000;

            m.Show();
        }
    }
}
