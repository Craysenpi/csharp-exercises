using System;

namespace DataTypeConversionAndCasting
{
    class Program
    {
        static void Main(string[] args)
        {
            // =========================================================================
            // 1. IMPLICIT CONVERSION (Implicit Type Casting)
            // =========================================================================
            // - Happens automatically when converting a smaller type to a larger type size.
            // - Safe and no data loss occurs.
            // Char -- Int -- Long -- Float -- Double
            // special case: byte -- short -- int -- long -- float -- double
            // asciiCode for converting the char into asciiCode

            int myInt = 9;
            double myDouble = myInt; // Automatic conversion: int to double
            Console.WriteLine(myDouble); // Output: 9


            // =========================================================================
            // 2. EXPLICIT CONVERSION (Explicit Type Casting / Cast Operator)
            // =========================================================================
            // - Done manually using parentheses (targetType).
            // - Used when converting a larger type to a smaller type size.
            // - Potential data loss (e.g., fractional numbers getting truncated).

            double doubleNum = 9.78;
            int intNum = (int)doubleNum; // Manual casting: double to int
            Console.WriteLine(intNum); // Output: 9 (decimal portion is dropped)


            // =========================================================================
            // 3. CONVERSION METHODS (Built-in Convert Class)
            // =========================================================================
            // - Used to convert between incompatible types (e.g., String to Numeric types).

            string stringVal = "123";
            bool boolVal = true;

            int parsedInt = Convert.ToInt32(stringVal);     // String to int
            float parsedFloat = Convert.ToSingle(stringVal); //String to float
            double parsedDouble = Convert.ToDouble("45.67"); // String to double
            string parsedString = Convert.ToString(boolVal); // Bool to string

            Console.WriteLine(parsedInt);    // Output: 123
            Console.WriteLine(parsedDouble); // Output: 45.67
            Console.WriteLine(parsedString); // Output: "True"


            // =========================================================================
            // 4. PARSING METHODS (Parse & TryParse)
            // =========================================================================
            // - Ideal for converting user input strings into actual numeric or logical types.

            // Parse(): Converts string to target type; throws an error if string is invalid.
            string inputAge = "25";
            int age = int.Parse(inputAge);

            // TryParse(): Safely attempts conversion without throwing an exception if it fails.
            string inputGpa = "3.8";
            bool isSuccess = double.TryParse(inputGpa, out double gpa);

            if (isSuccess)
            {
                Console.WriteLine("Parsed GPA: " + gpa); // Output: Parsed GPA: 3.8
            }
        }
    }
}