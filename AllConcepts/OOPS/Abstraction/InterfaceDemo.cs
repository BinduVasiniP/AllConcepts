using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.AbstractionAndInterfaces
{
    interface IAnimal
    {
        void Eat();    // abstract by default
        void Move();
    }

    class Lion : IAnimal
    {
        public void Eat()
        {
            Console.WriteLine("Lion eats meat");
        }

        public void Move()
        {
            Console.WriteLine("Lion runs fast");
        }
    }

    class InterfaceDemo
    {
        static void Main()
        {
            Lion l = new Lion();
            l.Eat();
            l.Move();
        }
    }
}
