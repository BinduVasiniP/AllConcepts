using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.Arrays
{
    internal class Array1DDemo
    {
        static void Main()
        {
            // -----------------------------------------
            // 1D ARRAY (single-dimensional array)
            // -----------------------------------------

            int[] numbers = { 10, 20, 30, 40, 50 };

            // Accessing array elements using index
            Console.WriteLine("First Element: " + numbers[0]);
            Console.WriteLine("Second Element: " + numbers[1]);
            Console.WriteLine("Third Element: " + numbers[2]);
            Console.WriteLine("Fourth Element: " + numbers[3]);
            Console.WriteLine("Fifth Element: " + numbers[4]);
        }
    }
}
