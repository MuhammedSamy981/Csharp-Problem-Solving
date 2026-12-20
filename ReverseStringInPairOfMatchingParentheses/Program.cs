using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ReverseStringInPairOfMatchingParentheses
{
    class Program
    {
        public static void Main()
        {
            Console.WriteLine(ReverseRemoveParentheses("p(rq)st"));
            
            Console.WriteLine(ReverseRemoveParentheses("(p(rq)st)"));
            Console.WriteLine(ReverseRemoveParentheses("ab(cd(ef)gh)ij"));

            string s = "jhjhbj";
            Console.WriteLine(s.IndexOf('('));
            Console.ReadKey();
        }  

        public static string ReverseRemoveParentheses(string str)
        {   //p(rq)st 
            int lid = str.LastIndexOf('(');//lid=1 
            if (lid == -1)//lind!=-1
            {
                return str;// return pqrst
            }
            else
            {
                int rid = str.IndexOf(')', lid);//rid=4

                return ReverseRemoveParentheses(//p+qr+st=pqrst
                      str.Substring(0, lid)
                    + new string(str.Substring(lid + 1, rid - lid - 1).Reverse().ToArray())
                    + str.Substring(rid + 1)
                );
            }
        } 
    }
}
