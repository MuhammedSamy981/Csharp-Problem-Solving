using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TotalAndAvgDegreeOfSubjects
{
    class Program
    {
        static void Main(string[] args)
        {

            int studentNumrbes;
            int subjectNumbers;
            float sum = 0;
            float avg ;
            Console.WriteLine("Student numbers :");
            studentNumrbes = int.Parse(Console.ReadLine());

            Console.WriteLine("Subject numbers :");
            subjectNumbers = int.Parse(Console.ReadLine());


            int[,] arr = new int[studentNumrbes, subjectNumbers];
            for (int i = 0; i < studentNumrbes; i++)
            {
                for (int j = 0; j < subjectNumbers; j++)
                {
                    Console.WriteLine("Enter degree of subject {0} for stundent {1}", j + 1, i + 1);
                    arr[i, j] = int.Parse(Console.ReadLine());
                }
            Console.WriteLine();
            }

          //for dynamic subjects numbers for each student
          /*int[][] arr = new int[studentNumrbes][];
            for (int i = 0; i < arr.Length; i++)
            {
                System.Console.WriteLine("Enter nubemers of grades for student {0} :", i);
                subjectNumbers = int.Parse(System.Console.ReadLine());
                arr[i] = new int[subjectNumbers];
                for (int j = 0; j < arr[i].Length; j++)
                {
                    System.Console.WriteLine("Enter degree of subject {0} for stundent {1}", j + 1, i + 1);
                    arr[i][j] = int.Parse(System.Console.ReadLine());
                }
            }*/

            for (int i = 0; i < studentNumrbes; i++)
            {
                for (int j = 0; j < subjectNumbers; j++)
                {
                    sum += arr[i, j];
                }
                Console.WriteLine("Total degree of subjects for stundent {0} : {1}", i + 1, sum);
                sum = 0;
            }


            for (int i = 0; i < subjectNumbers; i++)
            {
                for (int j = 0; j < studentNumrbes; j++)
                {
                    sum += arr[j, i];
                }
                avg = sum / subjectNumbers;
                Console.WriteLine("Avrage subjects {0} for  all stundent : {1}", i + 1, avg);
                sum = 0;

            }

            Console.ReadKey();
        }
    }
}
