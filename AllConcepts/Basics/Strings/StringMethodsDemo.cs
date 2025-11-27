using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.Basics.Strings
{
    internal class StringMethodsDemo
    {
        static void Main()
        {
            string text = "  Hello World  ";

            // Length
            Console.WriteLine("Length: " + text.Length);

            // ToUpper and ToLower
            Console.WriteLine("Uppercase: " + text.ToUpper());
            Console.WriteLine("Lowercase: " + text.ToLower());

            // Contains
            Console.WriteLine("Contains 'World'? " + text.Contains("World"));

            // StartsWith / EndsWith
            Console.WriteLine("Starts with '  He'? " + text.StartsWith("  He"));
            Console.WriteLine("Ends with 'ld  '? " + text.EndsWith("ld  "));

            // IndexOf
            Console.WriteLine("Index of 'World': " + text.IndexOf("World"));

            // Substring
            Console.WriteLine("Substring (start 2, length 5): " + text.Substring(2, 5));

            // Replace
            Console.WriteLine("Replace 'World' → 'C#': " + text.Replace("World", "C#"));

            // Trim
            Console.WriteLine("Trimmed: '" + text.Trim() + "'");
        }
    }
}
