using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxAndMinNumbers
{
    class Program
    {
        static void Main(string[] args)
        {
                        int min = 0;
            int max = 0;
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Enter nmuber " + (i + 1) + " :");
                int num = int.Parse(Console.ReadLine());
                if (i == 0)
                {
                    max = min = num;
                }
                else
                {
                    if (max < num)
                    {
                        max = num;
                    }

                    if (min > num)
                    {
                        min = num;
                    }
                }


            }
            Console.WriteLine("Max :" + max);
            Console.WriteLine("Min :" + min);
            Console.ReadKey();
        }
    }
}
