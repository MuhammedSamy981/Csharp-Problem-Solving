using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace StackCollection
{
    class Program
    {
        static void Main(string[] args)
        {
            Stack s = new Stack(10);
            Console.WriteLine(s.IsEmpty());
            Console.WriteLine(s.IsFull());
            s.Push(1);//1
            s.Push(2);//1,2
            s.Push(3);//1,2,3
            s.Push(4);//1,2,3,4
            s.Push(5);//1,2,3,4,5
            s.Push(6);//1,2,3,4,5,6
            s.Push(7);//1,2,3,4,5,6,7
            s.Push(8);//1,2,3,4,5,6,7,8
            s.Push(9);//1,2,3,4,5,6,7,8,9
            s.Push(10);//1,2,3,4,5,6,7,8,9,10
            Console.WriteLine(s.IsEmpty());
            Console.WriteLine(s.IsFull());
            s.Push(12);//Full
            int x = s.Pop();//1,2,3,4,5,6,7,8,9
            Console.WriteLine(x);
            s.Pop();//1,2,3,4,5,6,7,8
            int t = s.Pop();//1,2,3,4,5,6,7
            Console.WriteLine(t);
            s.Pop();//1,2,3,4,5,6
            int i = s.Pop();//1,2,3,4,5
            Console.WriteLine(i);
            s.Pop();//1,2,3,4
            s.Pop();//1,2,3
            s.Pop();//1,2
            s.Pop();//1
            s.Pop();//Empty
            Console.WriteLine(s.IsEmpty());
            s.Pop();//not found number
            Console.ReadKey();
        }
    }
}
