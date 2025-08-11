using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession07
{
    static class Maths
    {
        
        private static int _OperationCount = 0;


        
        public static double Add(double a, double b)
        {
            _OperationCount++;
            return a + b;
        }

        public static double Subtract(double a, double b)
        {
            _OperationCount++;
            return a - b;
        }

      
        public static double Multiply(double a, double b)
        {
            _OperationCount++;
            return a * b;
        }

       
        public static double Divide(double a, double b)
        {
            _OperationCount++;
            if (b == 0)
            {
                Console.WriteLine("Error: Cannot divide by zero.");
                return double.NaN;
            }
            return a / b;
        }

        public static double Power(double BaseNumber, double exponent)
        {
            _OperationCount++;
            return Math.Pow(BaseNumber, exponent);
        }

       
        public static double Average(double[] numbers)
        {
            _OperationCount++;
            if (numbers.Length == 0)
                return 0;

            double sum = 0;
            foreach (double num in numbers)
            {
                sum += num;
            }
            return sum / numbers.Length;
        }

        
        public static void ShowOperationCount()
        {
            Console.WriteLine($"Total operations performed : {_OperationCount} ");
        }

    }
}