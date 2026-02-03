using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpAssignment
{
    class Program
    {
        // Class-level field for scope demonstrations
        static int classField = 100;

        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║           C# FUNDAMENTALS - ASSIGNMENT WITH ANSWERS                ║");
            Console.WriteLine("║                      20 Questions                                  ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════╝\n");



            #region Question 1: Regions
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 2: REGIONS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the purpose of #region and #endregion directives in C#? 
            //    How do they help in code organization?

            // A: The #region and #endregion directives in C# are used to define a block
            //    of code that can be used in the code editor. This
            //    helps improve code organization and readability(Mainly for documentation purpose)
            //   and for Faster navigation that can be expanded or collapsed as needed.
            //
            // ══════════════════════════════════════════════════════════════════════

            //Nested Region Example

            //Console.WriteLine("\n" + new string('-', 70) + "\n");
            #endregion

            #region Question 2: Variable Declaration - Explicit vs Implicit
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 3: VARIABLE DECLARATION - EXPLICIT VS IMPLICIT
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the difference between explicit and implicit variable 
            //    declaration in C#? Provide examples of both.
            //
            // ══════════════════════════════════════════════════════════════════════



            // EXPLICIT DECLARATION 
            // Defining the type of the variable inside the code so the compiler know which type is this variable
            // 
            //int name = 10;
            //Console.WriteLine($"Explicitly declared variable 'name' with value: {name}");


            //// IMPLICIT DECLARATION 
            //// let the compiler to infer the type of the variable based on the assigned value
            //var name2 = 10; 
            //Console.WriteLine(
            //    $"Implicitly declared variable 'name' with value: {name2}");

            #endregion

            #region Question 3: Constants
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 4: CONSTANTS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Write the syntax for declaring a constant in C#. Why would you use 
            //    a constant instead of a regular variable?
            //
            // A: A value that should not change throughout the program like Pi value
            // ══════════════════════════════════════════════════════════════════════



            // Constant examples
            //const double Pi = 3.14159;
            //Console.WriteLine($"Constant Pi has value: {Pi}");
            // Pi = 3.14; // This will cause a compile-time error


            #endregion

            #region Question 4: Class-level vs Method-level Scope
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 4: CLASS-LEVEL VS METHOD-LEVEL SCOPE
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Explain the difference between class-level scope and method-level 
            //    scope with examples.
            //
            // A: Class-level scope means that the variable is accessible from any method within the class.
            //   Method-level scope means that the variable is only accessible within
            //   the method it is declared in and it removed from stack after finishing the method.
            //   unlike the class-level variable which is stored in heap memory and accessible from any method inside the class.
            // ══════════════════════════════════════════════════════════════════════


            #endregion

            #region Question 5: Block-level Scope
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 5: BLOCK-LEVEL SCOPE
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is block-level scope? Give an example showing a variable that 
            //    is only accessible within a specific block.
            //
            // A: means the variable is aonly accessible within the block it is declared in like the if statement and loops.
            // ══════════════════════════════════════════════════════════════════════

            // Example:
            //var outerVariable = "I'm outside the block";
            //Console.WriteLine(outerVariable);
            //{
            //    // This is a new block
            //    var innerVariable = "I'm inside the block";
            //    Console.WriteLine(innerVariable);
            //}

            #endregion

            #region Question 6: Variable Lifetime - Local vs Static
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 6: VARIABLE LIFETIME - LOCAL VS STATIC
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is variable lifetime? Explain the lifetime of local variables 
            //    vs static variables.
            //
            // A: The duration for which the variable exists in memory during program execution.
            //   Local variables have a lifetime limited to the method or block they are defined in,
            //   while static variables persist for the entire lifetime of the application domain.
            // ══════════════════════════════════════════════════════════════════════


            #endregion

            #region Question 7: Garbage Collector
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 7: GARBAGE COLLECTOR
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the Garbage Collector in C#? How does it affect the 
            //    lifetime of objects?
            //
            // A: The Garbage Collector (GC) in C# is an automatic memory management
            // that remove the objects from heap memory or stack memory
            // ══════════════════════════════════════════════════════════════════════


            #endregion

            #region Question 8: Variable Shadowing
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 8: VARIABLE SHADOWING
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is variable shadowing in C#? Does C# allow shadowing in 
            //    nested blocks within the same method?
            //
            // A: Two varaibles with the same name in different scopes.
            // and yes it is allowed using this keyword or defining the class.object
            // ══════════════════════════════════════════════════════════════════════

            #endregion

            #region Question 9: C# Naming Rules
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 9: C# NAMING RULES
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: List five rules that must be followed when naming variables in C#.
            //
            // A: Names must start with a letter or _ (underscore).
            //    Can contain letters, digits, and underscores (no spaces).
            //    variable names are case-sensitive
            //    variable names should not be a reserved keyword like int,string...
            //    variable names should not start with special characters like @,#
            // ══════════════════════════════════════════════════════════════════════

            #endregion

            #region Question 10: Naming Conventions
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 10: NAMING CONVENTIONS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What naming conventions are recommended for: (a) local variables, 
            //    (b) class names, (c) constants?
            //
            // A: (a) local variables: camelCase , (b) class names: PascalCase ,
            //    (c) constants: All Uppercase With Underscores
            // ══════════════════════════════════════════════════════════════════════
            #endregion

            #region Question 11: Error Types
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 11: ERROR TYPES
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Compare and contrast syntax errors, runtime errors, and logical 
            //    errors. Provide an example of each.
            //
            // A: 
            // Syntax Errors: Mistakes in the code that detected by the compile like the ';'
            // Runtime Errors: Errors that Happen while program is running and crashed the program like DivideByZero & NullReference
            // Logical Errors: Flaws in the program's logic that lead to incorrect results like using + instead of *
            // ══════════════════════════════════════════════════════════════════════

            #endregion

            #region Question 12: Exception Handling Importance
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 12: EXCEPTION HANDLING IMPORTANCE
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Why is exception handling important in C#? What would happen if 
            //    you don't handle exceptions?
            //
            // A: it allows the program to continue running or fail gracefully instead of crashing.
            //    and really imporant for debugging and logging errors.
            // ══════════════════════════════════════════════════════════════════════


            #endregion

            #region Question 13: try-catch-finally
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 13: TRY-CATCH-FINALLY
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Write a code example demonstrating try-catch-finally. Explain when 
            //    the finally block executes.
            //
            // A: The finally block always executes after the try and catch blocks,
            // ══════════════════════════════════════════════════════════════════════

            // Example:
            //try
            //{ Console.WriteLine(
            //        "Attempting to divide by zero.");
            //        int result = 10 / int.Parse("0");
            //}
            //catch (DivideByZeroException ex)
            //{
            //    Console.WriteLine(
            //        $"Catch block: Caught a DivideByZeroException.\n {ex.Message}\n\n");
            //}
            //finally
            //{
            //    Console.WriteLine(
            //        "Finally block: Question 13: try-catch-finally executes.");
            //}


            #endregion

            #region Question 14: Common Built-in Exceptions
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 14: COMMON BUILT-IN EXCEPTIONS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: List and explain five common built-in exceptions in C# with 
            //    scenarios when each would occur.
            //
            // 
            // ══════════════════════════════════════════════════════════════════════
            // NullReferenceException : Occure when passing a null object and trying to access its build-in methods or properties.
            //try
            //{
            //    string str = null;
            //    Console.WriteLine(str.Length);
            //}
            //catch (NullReferenceException ex)
            //{
            //    Console.WriteLine($"Caught NullReferenceException: {ex.Message}\n");
            //}

            // DivideByZeroException : Occure when trying to divide a number by zero.
            //try
            //{
            //    int zero = 0;
            //    int result = 10 / zero;
            //}
            //catch (DivideByZeroException ex)
            //{
            //    Console.WriteLine($"Caught DivideByZeroException: {ex.Message}\n");
            //}
            // FormatException : Occure when trying to convert a string to a number but the string is not in a correct format.
            //try
            //{
            //    int number = int.Parse("NotANumber");
            //}
            //catch (FormatException ex)
            //{
            //    Console.WriteLine($"Caught FormatException: {ex.Message}\n");
            //}
            // IndexOutOfRangeException : Occure when trying to access an array element with an index that is outside the bounds of the array.
            //try
            //{
            //    int[] array = new int[3];
            //    int value = array[5];
            //}
            //catch (IndexOutOfRangeException ex)
            //{
            //    Console.WriteLine($"Caught IndexOutOfRangeException: {ex.Message}\n");
            //}
            // FileNotFoundExceptionn : Occure when trying to access a file that does not exist or wrong path.
            //try
            //{
            //
            //    System.IO.File.Read
            //        .AllText("nonexistentfile.txt");
            //}
            //catch (System.IO.FileNotFoundException ex)
            //{
            //    Console.WriteLine($"Caught FileNotFoundException: {ex.Message}\n");
            //}



            #endregion

            #region Question 15: Multiple catch Blocks
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 15: MULTIPLE CATCH BLOCKS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Why is the order of catch blocks important when handling multiple 
            //    exceptions? Write code showing correct ordering.
            //
            // A: less code and more specific exceptions should be caught first
            // ══════════════════════════════════════════════════════════════════════
            //try
            //{
            //    int zero = 0;
            //    int result = 10 / zero;
            //}
            //catch (DivideByZeroException ex)
            //{
            //    Console.WriteLine($"Caught DivideByZeroException: {ex.Message}\n");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Caught General Exception: {ex.Message}\n");
            //}


            #endregion

            #region Question 16: throw Keyword
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 16: THROW KEYWORD
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the difference between 'throw' and 'throw ex' when 
            //    re-throwing an exception? Which one preserves the stack trace?
            //
            // A: 'throw' preserves the original stack trace, while 'throw ex' resets
            //    the trace to the current location, losing the original context and
            //    not passing to another block.
            // ══════════════════════════════════════════════════════════════════════
            #endregion

            #region Question 17: Stack and Heap Memory
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 17: STACK AND HEAP MEMORY
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Explain the differences between Stack and Heap memory in C#. 
            //    What types of data are stored in each?
            //
            // A: Stack is used for primitive types and method call management,
            //    while Heap is used for reference types and dynamic memory
            //    allocation like array and linked list.
            // ══════════════════════════════════════════════════════════════════════


            #endregion

            #region Question 18: Value Types vs Reference Types
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 18: VALUE TYPES VS REFERENCE TYPES
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Write a code example showing how value types and reference types 
            //    behave differently when assigned to another variable.
            //
            // ══════════════════════════════════════════════════════════════════════

            //int valueType1 = 10;
            //int valueType2 = valueType1;

            //valueType2 = 20; 
            //Console.WriteLine(
            //    $"Value Types - valueType1: {valueType1}, valueType2: {valueType2}");

            //// Reference Types Example
            //int[] referenceType1 = { 1, 2, 3 };
            //int[] referenceType2 = referenceType1; // Copying the reference
            //referenceType2[0] = 10; // Modifying the array through the second reference but both of them point to the same address in heap memory
            //Console.WriteLine(
            //    $"Reference Types - referenceType1[0]: {referenceType1[0]}, referenceType2[0]: {referenceType2[0]}");

            //Console.WriteLine(
            //    "\nNote: Modifying referenceType2 also affected referenceType1 since both reference the same array in heap memory.\n");


            #endregion

            #region Question 19: Object in C#
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 19: OBJECT IN C#
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Why is 'object' considered the base type of all types in C#? 
            //    What methods does every type inherit from System.Object?
            //
            // A: Because all types in C# directly or indirectly derive from System.Object.
            //    - Methods inherited by every type (ToString, Equals, GetHashCode, GetType)
            // ══════════════════════════════════════════════════════════════════════



            #endregion

        }

    }

    
}