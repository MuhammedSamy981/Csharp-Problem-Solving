using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;

namespace SelectionSort
{
    class Program
    {
        static void Main(string[] args)
        {
            ArrayList arrayList = new ArrayList();
            arrayList.Add(5);
            arrayList.Add(7);
            arrayList.Add(1);
            arrayList.Add(3);
            arrayList.Add(2);
            sort(arrayList);
            for (int i = 0; i < arrayList.Count; i++)
            {
                Console.Write(arrayList[i] + " ");
            }
            Console.ReadKey();
        }


        //select sort
        //   ex: 10,6,8,7
        //       6,10,8,7
        //       6,8,10,7
        //       6,7,10,8
        //       6,7,8,10
        public static void sort(ArrayList arrayList)
        {
            int pos_min, temp;
            for (int i = 0; i < arrayList.Count - 1; i++)
            {
                pos_min = i;
                for (int j = i + 1; j < arrayList.Count; j++)
                {
                    if ((int)arrayList[j] < (int)arrayList[pos_min])
                    {
                        pos_min = j;
                    }

                }

                if (pos_min != i)
                {
                    temp = (int)arrayList[i];
                    arrayList[i] = arrayList[pos_min];
                    arrayList[pos_min] = temp;
                }
            }

        }
    }
}
