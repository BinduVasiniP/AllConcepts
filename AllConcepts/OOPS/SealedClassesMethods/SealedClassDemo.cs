using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.SealedClassesMethods
{
    sealed class FinalClass
    {
        public void Show()
        {
            Console.WriteLine("This is a sealed class.");
        }
    }

    // class Child : FinalClass  // ❌ Error: cannot inherit from sealed class
    // {
    // }

    class SealedClassDemo
    {
        static void Main()
        {
            FinalClass obj = new FinalClass();
            obj.Show();
        }
    }
}
