using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpTotalExample
{
    class Generic<T>
    {
        public delegate void Print(T t);
        
        T x;
        T y;
        public void Swap(ref T x,ref T y) 
        {
            T temp;
            temp = x;
            x = y;
            y = temp;
        }

    }
}
