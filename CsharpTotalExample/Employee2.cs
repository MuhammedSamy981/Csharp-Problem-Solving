using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpTotalExample
{
    enum Day { Sat,Sun,Mon,Tus,Wed,Thu,Fri }
    enum Position { Manager, Supervisor, Employee, Undefined };
    public delegate float CalculateSalaryEventHandler(float salary);
    public delegate void PrintWelcomeMessage();
    public delegate void PrintEmployeeInfo();

    interface Calculate { float CalculateAnnualSalary(float salary); }
    partial class Employee:Calculate
    {
        private int id;
        public int ID { get { return id; } set { id = value; } }
        public string Name { get; set; }
        public Position Position { get; set; }
        List<Day> workDays = new List<Day>();
        public List<Day> WorkDays { get { return workDays; } }
        ArrayList relativeNames = new ArrayList();
        public ArrayList RelativeNames { get { return relativeNames; } }
        public event CalculateSalaryEventHandler CalculateSalary;
        public float AnnualSalary { get; set; }
        private int[] hours;
        private int size;
                
        public int this[int index] 
        {
            get {
                int temp;
                if (index >= 0 && index < size) 
                {
                    temp = hours[index];
                }
                else 
                {
                    temp = 0;
                }
                return temp;
            }

            set 
            {
                if (index >= 0 && index < size)
                {
                    hours[index] = value;
                }
            }
        }
    }
}
