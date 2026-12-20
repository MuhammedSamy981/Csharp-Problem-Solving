using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SumOfDigits
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Input a number(integer): ");
            int n = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Sum of digits: {0}", Sum(n));
            Console.ReadKey();
        }

        public static int Sum(int n)
        {
            if (n / 10 == 0) return n;

            return n % 10 + Sum(n / 10);
        }
    }
}
