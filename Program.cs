using System;

namespace CalculateDefiniteIntegral
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Func<double, double> F1 = x => x * x;
            Func<double, double> F2 = x => Math.Cos(x);
            Func<double, double> F3 = x => x * x + 2 * x;

            int n = 1000;

            Console.WriteLine("Calculate determined integral Recursive :");
            Console.WriteLine($"Integral of x^2 from 0 to 2: {CalculateDetermineIntegralRecursive(F1, 0, 2, n)}");
            Console.WriteLine($"Integral of Cos(x) from -pi/2 to pi/2: {CalculateDetermineIntegralRecursive(F2, -Math.PI / 2, Math.PI / 2, n)}");
            Console.WriteLine($"Integral of x^2 + 2x from 0 to 2: {CalculateDetermineIntegralRecursive(F3, 0, 2, n)}");

            Console.WriteLine("\nCalculate determined integral Iterative:");
            Console.WriteLine($"Integral of x^2 from 0 to 2: {CalculateDetermineIntegralIterative(F1, 0, 2, n)}");
            Console.WriteLine($"Integral of Cos(x) from -pi/2 to pi/2: {CalculateDetermineIntegralIterative(F2, -Math.PI / 2, Math.PI / 2, n)}");
            Console.WriteLine($"Integral of x^2 + 2x from 0 to 2: {CalculateDetermineIntegralIterative(F3, 0, 2, n)}");
        }
        static double CalculateDetermineIntegralRecursive(Func<double, double> f, double a, double b, int n)
        {
            if (n == 1)
            {
                return (f(a) + f(b)) * (b - a) / 2;
            }
            else
            {
                double h = (b - a) / n;
                double x = a + h;
                double sum = 0;
                for (int i = 1; i < n; i++)
                {
                    sum += f(x);
                    x += h;
                }
                return (CalculateDetermineIntegralRecursive(f, a, b, n - 1) + h * sum) / 2;
            }
        }
        static double CalculateDetermineIntegralIterative(Func<double, double> f, double a, double b, int n)
        {
            double h = (b - a) / n;
            double sum = (f(a) + f(b)) / 2;
            for (int i = 1; i < n; i++)
            {
                sum += f(a + i * h);
            }
            return h * sum;
        }

    }
   
}
