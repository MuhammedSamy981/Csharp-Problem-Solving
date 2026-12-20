using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tasks_in_Csharp_test
{
    class Program
    {
        static void Main(string[] args)
        {

            int[] array = new int[3] { 1, 2, 3 };
            array = Resize(2, array);
            Console.WriteLine("Length: " + array.Length);
            Console.WriteLine("Array: ");
            foreach (var item in array)
            {
                Console.Write(item + " ");
            }
            array = Resize(5, array);
            array[2] = 3;
            array[3] = 4;
            array[4] = 5;
            Console.WriteLine("\nLength: " + array.Length);
            Console.WriteLine("Array: ");
            foreach (var item in array)
            {
                Console.Write(item + " ");
            }
            Console.ReadKey();

        }
        public static int[] Resize(int length, int[] arrayay)
        {
            int[] newarrayay = new int[length];
            arrayay.Take(length).ToArray().CopyTo(newarrayay, 0);
            return newarrayay;
        }

    }
}