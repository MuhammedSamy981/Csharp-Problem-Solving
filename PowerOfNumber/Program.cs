using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerOfNumber
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number :");
            int number = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the exponent :");
            int exponent = int.Parse(Console.ReadLine());

            int result = Power(number, exponent);

            Console.WriteLine("Result : {0}", result);

            Console.ReadKey();
        }


        public static int Power(int n, int p)
        {
            int result;
            if (p == 0)
            {
                return 1;
            }
            if (p == 1)
            {
                return n;
            }
            result = n * Power(n, p - 1);
            return result;
        }
    }
}