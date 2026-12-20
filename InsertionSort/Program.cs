using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;

namespace InsertionSort
{
    class Program
    {
        static void Main(string[] args)
        {

            int[] array = { 10, 6, 8, 7 };
            Sort(array);
            for (int j = 0; j < array.Length; j++)
            {
                Console.Write(array[j] + " ");
            }

            Console.ReadKey();
        }

        //insertion sort
        //    ex: 10,6,8,7
        //        6,10,8,7
        //        6,8,10,7
        //        6,8,7,10
        //        6,7,8,10
        public static void Sort(int[] array)
        {
            int j;
            for (int i = 1; i < array.Length; i++)
            {
                j = i;
                while (j > 0)
                {
                    if (array[j] < array[j - 1])
                    {
                        int t = array[j];
                        array[j] = array[j - 1];
                        array[j - 1] = t;
                    }
                    j--;
                }
            }
        }
    }
}
