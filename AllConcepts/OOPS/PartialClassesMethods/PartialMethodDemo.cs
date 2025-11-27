using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.PartialClassesMethods
{
    // -----------------------------------------
    // PART 1 – Declaring partial method
    // -----------------------------------------
    partial class MyClass
    {
        partial void Show();   // declaration

        public void CallMethod()
        {
            Show();  // call partial method
        }
    }

    // -----------------------------------------
    // PART 2 – Implementing partial method
    // -----------------------------------------
    partial class MyClass
    {
        partial void Show()   // implementation
        {
            Console.WriteLine("Hello from partial method!");
        }
    }

    class PartialMethodDemo
    {
        static void Main()
        {
            MyClass obj = new MyClass();
            obj.CallMethod();
        }
    }
}
