using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactorialCalc
{
    public static class FactorialCalculator
    {
        public static int CalculateFactorial(int number)
        {
            int factorial;
            if (number == 0)
            {
                return 1;
            }
            else if (number < 0)
            {
                throw new ArgumentException("A szám nem lehet negatív");
            }
            else
            {
                factorial = number;
                for (int i = number - 1; i > 0; i--)
                {
                    factorial *= i;
                }
                return factorial;
            }
                              
        }
        static void Main(string[] args)
        {
            Console.WriteLine(CalculateFactorial(10));
            Console.ReadKey();
        }
    }
}
