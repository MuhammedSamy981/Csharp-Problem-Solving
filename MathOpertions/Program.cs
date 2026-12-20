using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mathoperators
{
    class Program
    {
        static void Main(string[] args)
        {
            int count = 1;

            while (count == 1)
            {
                Console.WriteLine("\n1-Add\n2-Subtract\n3-Multiply\n4-Divided\n5-Exit\n");

                Console.WriteLine("Choose the operator number");

                int operatorNumber = int.Parse(Console.ReadLine());

                if (operatorNumber < 1 || operatorNumber > 5)
                {
                    Console.WriteLine("\nOoperator not found");
                }
                else if (operatorNumber == 5)
                {
                    count = 0;
                }
                else
                {
                    Console.WriteLine("Add first number");

                    int firstNumberber = int.Parse(Console.ReadLine());

                    Console.WriteLine("Add second number");

                    int secondNumberber = int.Parse(Console.ReadLine());

                    if (operatorNumber == 4 && secondNumberber == 0)
                    {
                        Console.WriteLine("\nCan not divide by zero");
                    }
                    else
                    {
                        int result = Calculate(firstNumberber, secondNumberber, operatorNumber);
                        Console.WriteLine("\nResult: {0}", result);
                        Console.WriteLine();
                    }


                }


            }
        }

        public static int Calculate(int firstNumber, int secondNumber, int operatorNumber)
        {
            switch (operatorNumber)
            {
                case 1:
                    return firstNumber + secondNumber;

                case 2:
                    return firstNumber - secondNumber;

                case 3:
                    return firstNumber * secondNumber;

                case 4:
                    return firstNumber / secondNumber;

            }
            return 0;
        }
    }
}
