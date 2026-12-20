using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    public delegate int Operator(int number1, int number2);
    public delegate void DividingBy0(string message);


    class Opertion
    {
        public static event DividingBy0 Active;

        public static void Alert(int n)
        {
            if (n == 0)
            {
                if (Active != null)
                {
                    Active("Can not divide by 0");
                }
            }
        }
        public static int Sum(int number1, int number2)
        {
            return number1 + number2;
        }

        public static int Subtract(int number1, int number2)
        {
            return number1 - number2;
        }

        public static int Mlutiply(int number1, int number2)
        {
            return number1 * number2;
        }

        public static int Divide(int number1, int number2)
        {
            return number1 / number2;
        }

        public static int Modulo(int number1, int number2)
        {
            return number1 % number2;
        }

        public static int GetResult(Operator op, int number1, int number2)
        {
            return op(number1, number2);
        }
    }
}
