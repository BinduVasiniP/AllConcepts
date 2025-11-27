using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.DataTypesVarInpOupOperators
{
    class AllOperatorsDemo
    {
        static void Main()
        {
            // --------------------------------------------------------
            // 1. ARITHMETIC OPERATORS
            // --------------------------------------------------------
            int a = 10;
            int b = 4;

            int addition = a + b;        // 10 + 4 = 14
            int subtraction = a - b;     // 10 - 4 = 6
            int multiplication = a * b;  // 10 * 4 = 40
            int division = a / b;        // 10 / 4 = 2 (integer division)
            int modulus = a % b;         // 10 % 4 = 2 (remainder)


            // --------------------------------------------------------
            // 2. ASSIGNMENT OPERATORS
            // --------------------------------------------------------
            int x = 5;

            x += 3;  // x = x + 3 → 8
            x -= 2;  // x = x - 2 → 6
            x *= 4;  // x = x * 4 → 24
            x /= 3;  // x = x / 3 → 8
            x %= 5;  // x = x % 5 → 3


            // --------------------------------------------------------
            // 3. COMPARISON OPERATORS (returns bool)
            // --------------------------------------------------------
            int p = 7;
            int q = 10;

            bool equal = (p == q);         // false
            bool notEqual = (p != q);      // true
            bool greater = (p > q);        // false
            bool less = (p < q);           // true
            bool greaterOrEqual = (p >= 7); // true
            bool lessOrEqual = (q <= 5);    // false


            // --------------------------------------------------------
            // 4. LOGICAL OPERATORS
            // --------------------------------------------------------
            bool cond1 = true;
            bool cond2 = false;

            bool andOp = cond1 && cond2;   // true AND false = false
            bool orOp = cond1 || cond2;    // true OR false = true
            bool notOp = !cond1;           // NOT true = false


            // --------------------------------------------------------
            // 5. UNARY OPERATORS
            // --------------------------------------------------------
            int m = 10;

            int preIncrement = ++m; // increments first, then uses → m=11, result=11
            int postIncrement = m++; // uses first, then increments → result=11, m=12

            int preDecrement = --m; // m=11 → result=11
            int postDecrement = m--; // result=11 → m=10

            int positive = +m; // unary plus
            int negative = -m; // unary minus (makes negative)


            // --------------------------------------------------------
            // 6. TERNARY OPERATOR (condition ? true : false)
            // --------------------------------------------------------
            int age = 17;
            string status = (age >= 18) ? "Adult" : "Minor";


            // --------------------------------------------------------
            // OUTPUT SECTION
            // --------------------------------------------------------
            Console.WriteLine("=== Arithmetic Operators ===");
            Console.WriteLine("Addition: " + addition);
            Console.WriteLine("Subtraction: " + subtraction);
            Console.WriteLine("Multiplication: " + multiplication);
            Console.WriteLine("Division: " + division);
            Console.WriteLine("Modulus: " + modulus);

            Console.WriteLine("\n=== Assignment Operators ===");
            Console.WriteLine("Final value of x: " + x);

            Console.WriteLine("\n=== Comparison Operators ===");
            Console.WriteLine("Equal: " + equal);
            Console.WriteLine("Not Equal: " + notEqual);
            Console.WriteLine("Greater: " + greater);
            Console.WriteLine("Less: " + less);
            Console.WriteLine("Greater or Equal: " + greaterOrEqual);
            Console.WriteLine("Less or Equal: " + lessOrEqual);

            Console.WriteLine("\n=== Logical Operators ===");
            Console.WriteLine("AND: " + andOp);
            Console.WriteLine("OR: " + orOp);
            Console.WriteLine("NOT: " + notOp);

            Console.WriteLine("\n=== Unary Operators ===");
            Console.WriteLine("Pre-Increment: " + preIncrement);
            Console.WriteLine("Post-Increment: " + postIncrement);
            Console.WriteLine("Pre-Decrement: " + preDecrement);
            Console.WriteLine("Post-Decrement: " + postDecrement);
            Console.WriteLine("Unary Plus: " + positive);
            Console.WriteLine("Unary Minus: " + negative);

            Console.WriteLine("\n=== Ternary Operator ===");
            Console.WriteLine("Status: " + status);
        }
    }
}
