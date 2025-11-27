using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Polymorphism
{
    class Shape
    {
        public virtual void Draw()
        {
            Console.WriteLine("Drawing shape");
        }
    }

    class Circle : Shape
    {
        public override void Draw()
        {
            Console.WriteLine("Drawing circle");
        }
    }

    class Square : Shape
    {
        public override void Draw()
        {
            Console.WriteLine("Drawing square");
        }
    }

    class PolymorphismExampleDemo
    {
        static void Main()
        {
            Shape s;

            s = new Circle();
            s.Draw();  // circle

            s = new Square();
            s.Draw();  // square
        }
    }
}
