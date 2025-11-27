using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.Arrays
{
    internal class Array2DDemo
    {
        static void Main()
        {
            // -----------------------------------------
            // 2D ARRAY (Matrix form)
            // -----------------------------------------

            int[,] matrix =
            {
            { 1, 2 },   // row 0
            { 3, 4 }    // row 1
        };

            // Accessing 2D array values
            Console.WriteLine("Element [0,0]: " + matrix[0, 0]);
            Console.WriteLine("Element [0,1]: " + matrix[0, 1]);
            Console.WriteLine("Element [1,0]: " + matrix[1, 0]);
            Console.WriteLine("Element [1,1]: " + matrix[1, 1]);
        }
    }
}
