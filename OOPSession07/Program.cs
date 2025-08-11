using System;

namespace OOPSession07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("       [Math Operation]");
            Console.WriteLine("Add     : " + Maths.Add(199, 1));
            Console.WriteLine("Subtract: " + Maths.Subtract(102, 2));
            Console.WriteLine("Multiply: " + Maths.Multiply(10, 15));
            Console.WriteLine("Divide  : " + Maths.Divide(424, 2));
            Console.WriteLine("Power   : " + Maths.Power(2, 3));
            Console.WriteLine("Average : " + Maths.Average(new double[] { 10, 20, 30, 40 }));

            Maths.ShowOperationCount();
        }

       
    }
}    


