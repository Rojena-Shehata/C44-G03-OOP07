using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//            Define a class Maths that has six methods: 
//1. Add – takes two parameters and returns their sum.
//2. Subtract – takes two parameters and returns their difference.
//3. Multiply – takes two parameters and returns their product.
//4. Divide – takes two parameters and returns their quotient(handle
//division by zero). 
//5. Power – takes two parameters and returns the first number raised
//to the power of the second.
//6. Average – takes an array of numbers and returns their average.

namespace Assignment
{
    public static class Maths
    {
        private static int operationCount=0;
        
        public static void ShowOperationCount()
        {
            Console.WriteLine($"total operations have been performed: {operationCount}");
        }
        private static void countOperation()
        {
             operationCount++;
        }
        public static double ADD(double x, double y) 
        {
            countOperation();
            return x + y; 
        }
        public static double Subtract(double x, double y) 
        {
            countOperation();
            return x - y; 
        }
        public static double Multiply(double x, double y) 
        {
            countOperation();
            return x * y; 
        }
        
        public static double Divide(double x, double y) 
        {
            if (y == 0)
            {
                Console.Write("Invalid Devide By Zero: ");
                return double.NaN;
            }
            countOperation();
            return x / y; 
        }
        public static double Power(double num, double pow) 
        {
            countOperation();
            return Math.Pow(num,pow); 
        }
        public static double Average(double[] arr) 
        {

            if (arr == null||arr.Length==0 )
            {
                Console.Write("Invalid input array: ");
                return double.NaN;

            }

            double sum = 0;
            foreach (double x in arr)
            {
                sum += x;
            }
            countOperation();
            return sum /arr.Length; 
        }


    }
}
