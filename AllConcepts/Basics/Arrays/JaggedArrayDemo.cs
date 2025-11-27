using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.Arrays
{
    internal class JaggedArrayDemo
    {
        static void Main()
        {
            // -----------------------------------------
            // JAGGED ARRAY (array of arrays)
            // -----------------------------------------

            // Creating a jagged array with 3 rows
            int[][] jagged = new int[3][];

            // Initializing each row with different sizes
            jagged[0] = new int[] { 10, 20 };           // 2 elements
            jagged[1] = new int[] { 30, 40, 50 };       // 3 elements
            jagged[2] = new int[] { 60 };               // 1 element


            // -----------------------------------------
            // ACCESSING JAGGED ARRAY VALUES
            // -----------------------------------------

            Console.WriteLine("First row, first value: " + jagged[0][0]);
            Console.WriteLine("First row, second value: " + jagged[0][1]);

            Console.WriteLine("Second row, first value: " + jagged[1][0]);
            Console.WriteLine("Second row, second value: " + jagged[1][1]);
            Console.WriteLine("Second row, third value: " + jagged[1][2]);

            Console.WriteLine("Third row, first value: " + jagged[2][0]);
        }
    }
}
