using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SumOfPrimeNumbers
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\nSum of the first 500 prime numbers: ");
            long sum = 0;
            int ctr = 0;
            int n = 2;
            while (ctr < 500)
            {
                if (IsPrime(n))
                {
                    sum += n;
                    ctr++;
                }
                n++;
            }

            Console.WriteLine(sum.ToString());
       
            Console.ReadKey();
        }

        public static bool IsPrime(int n)
        {
            if (n == 1) return false;
            if (n == 2) return true;

            int x = (int)Math.Floor(Math.Sqrt(n));

            for (int i = 2; i <= x; ++i)
            {
                if (n % i == 0) return false;
            }

            return true;
        }
    }
}
