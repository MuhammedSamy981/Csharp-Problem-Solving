using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QueueCollection
{
    class Program
    {
        static void Main(string[] args)
        {
            Queue q = new Queue(10);
            Console.WriteLine(q.IsEmpty());
            Console.WriteLine(q.IsFull());
            q.Enqueue(1);//1
            q.Enqueue(2);//1,2
            q.Enqueue(3);//1,2,3
            q.Enqueue(4);//1,2,3,4
            q.Enqueue(5);//1,2,3,4,5
            q.Enqueue(6);//1,2,3,4,5,6
            q.Enqueue(7);//1,2,3,4,5,6,7
            q.Enqueue(8);//1,2,3,4,5,6,7,8
            q.Enqueue(9);//1,2,3,4,5,6,7,8,9
            q.Enqueue(10);//1,2,3,4,5,6,7,8,9,10
            Console.WriteLine(q.IsEmpty());
            Console.WriteLine(q.IsFull());
            q.Enqueue(12);//Full
            int x = q.Dequeue();//2,3,4,5,6,7,8,9,10
            Console.WriteLine(x);
            q.Dequeue();//3,4,5,6,7,8,9,10
            int t = q.Dequeue();//4,5,6,7,8,9,10
            Console.WriteLine(t);
            q.Dequeue();//5,6,7,8,9,10
            int i = q.Dequeue();//6,7,8,9,10
            Console.WriteLine(i);
            q.Dequeue();//7,8,9,10
            q.Dequeue();//8,9,10
            q.Dequeue();//9,10
            q.Dequeue();//10
            q.Dequeue();//Empty
            Console.WriteLine(q.IsEmpty());
            q.Dequeue();//not found number
            Console.ReadKey();
        }
    }
}
