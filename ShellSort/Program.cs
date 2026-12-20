using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ShellSort
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] array = new int[] { 5, -4, 11, 0, 18, 22, 67, 51, 6 };
            int length= array.Length;
            Console.WriteLine("Original array elements :");
            ShowarrayayElements(array);
            Sort(array, length);
            Console.WriteLine("\nSorted array elements :");
            ShowarrayayElements(array);
            Console.ReadKey();
        }

        static void Sort(int[] array, int arraySize)
        {
            int i, j, inc, temp;
            inc = 3;
            while (inc > 0)
            {
                for (i = 0; i < arraySize; i++)
                {
                    j = i;
                    temp = array[i];
                    while ((j >= inc) && (array[j - inc] > temp))
                    {
                        array[j] = array[j - inc];
                        j = j - inc;
                    }
                    array[j] = temp;
                }
                if (inc / 2 != 0)
                    inc = inc / 2;
                else if (inc == 1)
                    inc = 0;
                else
                    inc = 1;
            }
        }

        static void ShowarrayayElements(int[] array)
        {
            foreach (var element in array)
            {
                Console.Write(element + " ");
            }
            Console.Write("\n");

        }
    }
}
