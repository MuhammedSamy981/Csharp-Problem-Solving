using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpTotalExample
{
   static class ExtensionMethod
    {   
        public static int ToDoubleValue(this int n) 
        {
            return n * 2;
        }

        public static int ToMultiplyValue(this int n) 
        {
            return n * n;
        }
    }
}
