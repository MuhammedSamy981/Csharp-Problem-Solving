using System;
using System.Text;
using System.Threading.Tasks;

namespace ReversingNumber
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter a number to reverse: ");
            int num = int.Parse(Console.ReadLine());
            Console.WriteLine("Result :"+Revers(num));

            Console.ReadKey();
   
        }

        public static string Revers(int n)
        {
            string number = n.ToString();
            if (number.Length == 1)
            {
                return number;
            }
            return number[number.Length - 1] + Revers(n / 10);
        }

    }
}
