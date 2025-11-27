using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.DataTypesVarInpOupOperators
{
    class VariablesAndDataTypes
    {
        static void Main()
        {
            // -----------------------------------------
            // VALUE TYPES (Stored in Stack)
            // -----------------------------------------

            // byte → 0 to 255 (positive only)
            // .NET Type: System.Byte
            byte a = 100;

            // sbyte → -128 to 127 (positive + negative)
            // .NET Type: System.SByte
            sbyte b = -50;

            // short → -32,768 to 32,767
            // .NET Type: System.Int16
            short c = 30000;

            // ushort → 0 to 65,535
            // .NET Type: System.UInt16
            ushort d = 60000;

            // int → commonly used number type
            // Range: -2 billion to +2 billion
            // .NET Type: System.Int32
            int e = 100000;

            // uint → only positive numbers
            // .NET Type: System.UInt32
            uint f = 4000000000;

            // long → very large numbers
            // .NET Type: System.Int64
            long g = 900000000000;

            // ulong → only positive large numbers
            // .NET Type: System.UInt64
            ulong h = 1800000000000;

            // float → decimal number (approx 6–7 digits)
            // Must use 'f'
            // .NET Type: System.Single
            float i = 5.75f;

            // double → decimal (more precision)
            // .NET Type: System.Double
            double j = 50.123456;

            // decimal → high precision decimal (used in money)
            // Must use 'm'
            // .NET Type: System.Decimal
            decimal k = 5000.55m;

            // char → single character
            // .NET Type: System.Char
            char grade = 'A';

            // bool → true/false
            // .NET Type: System.Boolean
            bool isActive = true;


            // -----------------------------------------
            // REFERENCE TYPES (Stored in Heap)
            // -----------------------------------------

            // string → text data
            // .NET Type: System.String
            string name = "Alice";

            // object → base type of all types
            // .NET Type: System.Object
            object obj = 123;   // can hold anything

            // dynamic → decides type at runtime
            // .NET Type: System.Object (runtime binding)
            dynamic anything = "Hello";


            // -----------------------------------------
            // OUTPUT SECTION
            // -----------------------------------------

            Console.WriteLine("byte: " + a);
            Console.WriteLine("sbyte: " + b);
            Console.WriteLine("short: " + c);
            Console.WriteLine("ushort: " + d);
            Console.WriteLine("int: " + e);
            Console.WriteLine("uint: " + f);
            Console.WriteLine("long: " + g);
            Console.WriteLine("ulong: " + h);
            Console.WriteLine("float: " + i);
            Console.WriteLine("double: " + j);
            Console.WriteLine("decimal: " + k);
            Console.WriteLine("char: " + grade);
            Console.WriteLine("bool: " + isActive);
            Console.WriteLine("string: " + name);
            Console.WriteLine("object: " + obj);
            Console.WriteLine("dynamic: " + anything);
        }
    }
}
