using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QueueCollection
{
    class Queue
    {
        private int first = -1;
        private int last = -1;
        private int[] arr;

        public Queue(int size)
        {
            arr = new int[size];
        }

        public Boolean IsEmpty() {
            return first == -1 && last == -1;
            }
        public Boolean IsFull() {
            return (first == last && first!=-1) || (first == -1 && last == arr.Length - 1);
        }
        public void Enqueue(int v) {
            if (this.IsFull())
            {
                Console.WriteLine("Queue is full");
            }
            else
            {
                /*if (last == arr.Length - 1) { last = 0; }
                else
                last++;
                arr[last] = v;*/

                last = (last + 1) % arr.Length;
                arr[last] = v;
            }
        }
        public int Dequeue() {
            if (this.IsEmpty())
            {
                Console.WriteLine("Queue is empty");
                return -1;
            }
            else
            {
               /* if (first == arr.Length - 1) { first = 0; }
                else
                first++;
                int temp = arr[first];
                if (first == last) {
                    first = -1;
                    last = -1;
                }
                return temp;*/

                first = (first + 1) % arr.Length;
                int temp = arr[first];
                if (first == last) {
                    first = -1;
                    last = -1;
                }
                return temp;
                
            }
        }
    }
}
