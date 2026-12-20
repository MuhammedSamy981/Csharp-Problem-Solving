using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace StackCollection
{
    class Stack
    {
        private int first;
        private int last = -1;
        private int[] arr;

        public Stack(int size)
        {
            arr = new int[size];
            first = size;
        }

        public Boolean IsEmpty() {
            return first == arr.Length && last == -1;
            }
        public Boolean IsFull() {
            return first==arr.Length && last== arr.Length-1;
        }
        public void Push(int v) {
            if (this.IsFull())
            {
                Console.WriteLine("Stack is full");
            }
            else
            {
                last = (last + 1) % arr.Length;
                arr[last] = v;
            }
        }
        public int Pop() {
            if (this.IsEmpty())
            {
                Console.WriteLine("Stack is empty");
                return -1;
            }
            else
            {

                first = (first - 1) % arr.Length;
                int temp = arr[first];
                if (first==0) {
                    first =  arr.Length;
                    last = -1;
                }
                return temp;
                
            }
        }
    }
}
