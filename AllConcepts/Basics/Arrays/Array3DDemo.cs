using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.Arrays
{
    internal class Array3DDemo
    {
        static void Main()
        {
            // -----------------------------------------
            // 3D ARRAY
            // -----------------------------------------

            int[,,] cube =
            {
            {   // layer 0
                { 1, 2 },   // row 0
                { 3, 4 }    // row 1
            },
            {   // layer 1
                { 5, 6 },   // row 0
                { 7, 8 }    // row 1
            }
        };

            // Accessing 3D array values
            Console.WriteLine("cube[0,0,0]: " + cube[0, 0, 0]);
            Console.WriteLine("cube[0,0,1]: " + cube[0, 0, 1]);
            Console.WriteLine("cube[0,1,0]: " + cube[0, 1, 0]);
            Console.WriteLine("cube[0,1,1]: " + cube[0, 1, 1]);

            Console.WriteLine("cube[1,0,0]: " + cube[1, 0, 0]);
            Console.WriteLine("cube[1,0,1]: " + cube[1, 0, 1]);
            Console.WriteLine("cube[1,1,0]: " + cube[1, 1, 0]);
            Console.WriteLine("cube[1,1,1]: " + cube[1, 1, 1]);
        }
    }
}
