using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SumAndAvgOfNumberArray
{
    class Program
    {
        static void Main(string[] args)
        {
            double sum;
            double avg;
            Console.WriteLine("Enter array size :");
            int n = int.Parse(Console.ReadLine());
            int[] num = new int[n];
            for (int i = 0; i < num.Length; i++)
            {
                Console.WriteLine("Enter number {0} :", i + 1);
                num[i] = int.Parse(Console.ReadLine());
            }

            Calculate(out sum, out avg, num);

            Console.WriteLine("\nsum of numbers : {0} \navg of numbers : {1}", sum, avg);

            Console.ReadKey();
        }

        public static void Calculate(out double sum, out double avg, params int[] numbers)
        {
            sum = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                sum += numbers[i];
            }
            avg = sum / numbers.Length;
        }
    }
}
