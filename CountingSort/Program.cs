using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CountingSort
{
    class Program
    {
        static void Main(string[] args)
        {

            int[] array = {3,1,2};

            Console.WriteLine("Original array :");
            foreach (int a in array)
                Console.Write(a + " ");

            int[] sortedArray = new int[array.Length];

            // find smallest and largest value
            int minVal = array[0];
            int maxVal = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] < minVal) minVal = array[i];
                else if (array[i] > maxVal) maxVal = array[i];
            }

            // init array of frequencies
            int[] counts = new int[maxVal - minVal + 1];

            
            // init the frequencies
            //1,1,1
            for (int i = 0; i < array.Length; i++) 
            {
               counts[array[i] - minVal]++;
            }

            // recalculate
            //0,1,2
            counts[0]--;
            for (int i = 1; i < counts.Length; i++)
            {
                counts[i] = counts[i] + counts[i - 1];
                Console.WriteLine(counts[i]);
            }

            // Sort the array
            //1,2,3
            for (int i = array.Length - 1; i >= 0; i--)
            {
                sortedArray[counts[array[i] - minVal]] = array[i];
                Console.WriteLine(counts[array[i] - minVal]);
            }

            Console.WriteLine("\nSorted array :");
            foreach (int a in sortedArray)
                Console.Write(a + " ");
            Console.Write("\n");
            Console.ReadKey();
        }
    }

}