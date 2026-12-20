using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BogoSort
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>() { 2, 1, 3, 0 };
            Console.WriteLine("Sorting...");
            Sort(list, true, 5);
            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }

        static void Sort(List<int> list, bool announce, int delay)
        {
            int iteration = 0;
            while (!IsSorted(list))
            {
                if (announce)
                {
                    Print_Iteration(list, iteration);
                }
                if (delay != 0)
                {
                    //وقت العرض بين كل ترتيب
                    System.Threading.Thread.Sleep(Math.Abs(delay));
                }
                list = Remap(list);
                iteration++;
            }

            Print_Iteration(list, iteration);
            Console.WriteLine();
            Console.WriteLine("Bogo sort completed after {0} iterations.", iteration);
        }

        static void Print_Iteration(List<int> list, int iteration)
        {
            Console.Write("Bogo sort iteration {0}: ", iteration);
            for (int i = 0; i < list.Count; i++)
            {
                Console.Write(list[i]);
                if (i < list.Count)
                {
                    Console.Write(" ");
                }
            }
            Console.WriteLine();
        }
        static bool IsSorted(List<int> list)
        {
            for (int i = 0; i < list.Count - 1; i++)
            {
                if (list[i] > list[i + 1])
                {
                    return false;
                }
            }

            return true;
        }

        static List<int> Remap(List<int> list)
        {
            int temp;
            List<int> newList = new List<int>();
            Random r = new Random();

            while (list.Count > 0)
            {
                temp = (int)r.Next(list.Count);//هنا أرقام عشوائية لا تتخطى عدد العناصر الموجودة فى المصفوفة
                newList.Add(list[temp]);
                list.RemoveAt(temp);
            }
            return newList;
        }
    }
}
