using System.Collections.Generic;
using System.Reflection.Metadata;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //            Define a class Maths that has six methods: 
            //1. Add – takes two parameters and returns their sum.
            //2. Subtract – takes two parameters and returns their difference.
            //3. Multiply – takes two parameters and returns their product.
            //4. Divide – takes two parameters and returns their quotient(handle
            //division by zero). 
            //5. Power – takes two parameters and returns the first number raised
            //to the power of the second.
            //6. Average – takes an array of numbers and returns their average.

            //            Additional Requirements: 
            // Modify the program so that you do not have to create an instance
            //of the class to call any of the methods(make them static). 
            // Add a static field operationCount that keeps track of how many
            //times any method is called.
            // Add a static method ShowOperationCount() that prints how many
            //total operations have been performed.

            //            In Main(): 
            //1.Call each method with example values and print the results.
            //2.Call ShowOperationCount() at the end to display how many
            //operations were performed. 
            int x = -3; int y=3;
            Console.WriteLine($"{x} + {y} = {Maths.ADD(x, y)}");
            Console.WriteLine($"{x} - {y} = {Maths.Subtract(x, y)}");
            Console.WriteLine($"{x} * {y} = {Maths.Multiply(x, y)}");
            Console.WriteLine($"{x} / {y} = {Maths.Divide(x, y)}");
            Console.WriteLine($"{x} ^ {y} = {Maths.Power(x, y)}");

            Console.WriteLine($"average = {Maths.Average([1,2,3,4])}");
            Console.WriteLine();
            Maths.ShowOperationCount();
            


        }
    }
}
