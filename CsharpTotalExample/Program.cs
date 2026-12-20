using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpTotalExample
{
    class Program
    {
        public delegate void mydelegate(int x);
        static void Main(string[] args)
        {
            Console.Clear();

            List<Employee> employees = new List<Employee>();
            Employee e1 = new Employee(1, "Mohammed", (Position)0, 5);

            e1[0] = 8;
            e1[1] = 12;
            e1[2] = 7;
            e1[3] = 6;
            e1[4] = 5;

            e1.RelativeNames.Add("Ahmed");
            e1.WorkDays.Add(Day.Sun);
            e1.WorkDays.Add(Day.Mon);
            e1.WorkDays.Add(Day.Tus);
            e1.WorkDays.Add(Day.Wed);
            e1.WorkDays.Add(Day.Thu);
            e1.CalculateSalary += new CalculateSalaryEventHandler(OnCalc);
            e1.AnnualSalary = e1.CalculateAnnualSalary(1000);

            Employee e2 = new Employee()
            {
                ID = 2,
                Name = "Ahmed",
                Position = Position.Supervisor,
                RelativeNames = { "Mohamed", "Ali" },
                WorkDays = { Day.Sun, Day.Mon, Day.Tus, Day.Wed, Day.Thu }
            };

            e2[0] = 9;
            e2[1] = 4;
            e2[2] = 6;
            e2[3] = 8;
            e2[4] = 10;

            e2.CalculateSalary += new CalculateSalaryEventHandler(salary => salary * 12);
            e2.AnnualSalary = e2.CalculateAnnualSalary(500.ToDoubleValue());

            e2.CalculateSalary += new CalculateSalaryEventHandler(delegate (float salary) { return salary * 12; });
            e2.AnnualSalary = e2.CalculateAnnualSalary(100.ToMultiplyValue());


            Generic<Employee>.Print printEmployeeInfo = ShowEmployeeInfo;
            Generic<Employee>.Print printEmployeeRelativeNames = ShowEmployeeRelativeNames;
            Generic<Employee>.Print printEmployeeWorkDays = ShowEmployeeWorkDays;
            Generic<Employee>.Print printAll = printEmployeeInfo + printEmployeeRelativeNames + printEmployeeWorkDays;
            PrintEmployee:{
            Console.Title = "Employee Data";
            Console.WriteLine("Enter any key to print employee information...");
            Console.ReadKey();
            printAll.Invoke(e1);
            printAll.Invoke(e2);
            CalcAvgSalaries(e1.AnnualSalary, e2.AnnualSalary);
            }

            Generic<Employee> employeeData = new Generic<Employee>();
            employeeData.Swap(ref e1, ref e2);
            goto PrintEmployee;

        }

        public static void CalcAvgSalaries(params float[] salaries)
        {
            float avgSalaries = 0.00f;
            float total = 0;
            foreach (float salary in salaries)
            {
                total = total + salary;
            }
            avgSalaries = total / salaries.Length;
            Console.WriteLine("\nAverage Salaries :" + avgSalaries);
        }

        private static float OnCalc(float salary)
        {
            return salary * 12;
        }

        public static void ShowEmployeeInfo(Employee e)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine("\nEmployee ID: " + e.ID
            + "\nEmployee Name: " + e.Name
            + "\nEmployee Position: " + e.Position
            + "\nEmployee Annual Salary: " + e.AnnualSalary);
        }

        public static void ShowEmployeeRelativeNames(Employee e)
        {
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nRelative Names: ");
            foreach (var name in e.RelativeNames)
            {
                Console.WriteLine("- " + name);
            }
        }

        public static void ShowEmployeeWorkDays(Employee e)
        {
            int index = 0;

            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nWork Days: ");
            e.WorkDays.ForEach(day =>
            {            
                Console.WriteLine("- " + day + ": " + e[index] + " hours");
                index++;
            });
        }

    }
}
