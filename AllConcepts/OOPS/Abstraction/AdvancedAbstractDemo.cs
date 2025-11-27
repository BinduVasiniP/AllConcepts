using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Abstraction
{
    abstract class Shape
    {
        public abstract double Area();     // abstract
        public abstract double Perimeter(); // abstract

        public void Show()                   // normal method
        {
            Console.WriteLine("Calculating Shape...");
        }
    }

    class Rectangle : Shape
    {
        double width, height;

        public Rectangle(double w, double h)
        {
            width = w;
            height = h;
        }

        public override double Area()
        {
            return width * height;
        }

        public override double Perimeter()
        {
            return 2 * (width + height);
        }
    }

    class AdvancedAbstractDemo
    {
        static void Main()
        {
            Rectangle r = new Rectangle(5, 3);

            r.Show();
            Console.WriteLine("Area: " + r.Area());
            Console.WriteLine("Perimeter: " + r.Perimeter());
        }
    }
}
