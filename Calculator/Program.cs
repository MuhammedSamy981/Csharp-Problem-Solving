using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Operator op;
            int result;
            
            Console.WriteLine("enter first number");
            int num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("enter second number");
            int num2 = int.Parse(Console.ReadLine());
            Console.WriteLine("enter operator mark");
            char operatorMark = char.Parse(Console.ReadLine());
            switch (operatorMark)
            {
                case '+':

                    op = new Operator(Opertion.Sum);
                    result = Opertion.GetResult(op, num1, num2);
                    Console.WriteLine("Result: " + result);
                    break;
                case '-':
                    op = new Operator(Opertion.Subtract);
                    result = Opertion.GetResult(op, num1, num2);
                    Console.WriteLine("Result: " + result);
                    break;
                case '*':
                    op = new Operator(Opertion.Mlutiply);
                    result = Opertion.GetResult(delegate (int number1, int number2) { return number1 * number2; }, num1, num2);
                    Console.WriteLine("Result: " + result);
                    result = Opertion.GetResult((number1, number2) => number1 * number2, num1, num2);
                    Console.WriteLine("Result: " + result);
                    result = Opertion.GetResult(op, num1, num2);
                    Console.WriteLine("Result: " + result);
                    break;
                case '/':
                    op = new Operator(Opertion.Divide);
                    try
                    {
                        result = Opertion.GetResult(op, num1, num2);
                        Console.WriteLine("Result: " + result);
                    }
                    catch
                    {
                        Opertion.Active += new DividingBy0(OnAlert);
                        Opertion.Alert(num2);
                    }
                    break;
                case '%':
                    op = new Operator(Opertion.Modulo);
                    result = Opertion.GetResult(op, num1, num2);
                    Console.WriteLine("Result: " + result);
                    break;

                default:
                    Console.WriteLine("Operator mark not corrected");
                    result = 0;
                    Console.WriteLine("Result: " + result);
                    break;
            }




            Console.ReadKey();
        }


        public static void OnAlert(string message)
        {
            Console.WriteLine(message);
        }
    }
}
