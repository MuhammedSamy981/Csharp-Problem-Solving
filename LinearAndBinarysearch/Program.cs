using System;
using System.Collections;

namespace ConsoleApplication2
{
    class Program
    {
        static void Main(string[] args)
        {
            int index;
            int[] array = {1,2,3};
            index = LinearSearch(3,array);
            Console.WriteLine("Index: "+index);
            index = BinarySearch(2,array);
            Console.WriteLine("Index: "+index);
            Console.ReadKey();
        }

        static int LinearSearch(int key, int[] x)
        {
            for (int i = 0; i < x.Length; i++) {
                if (key == x[i]) { return i; }
            }
            return -1;
        }

        static int BinarySearch(int x, int[] array) 
        {
            int start = 0;
            int end = array.Length - 1;
            while (start <= end)
            {
                int middle = (start + end) / 2;
                if (array[middle] == x)
                {
                    return middle;
                }
                else if (array[middle] > x) { end = middle - 1; }
                else { start = middle + 1; }
            }
            return -1;
        }

    }
}