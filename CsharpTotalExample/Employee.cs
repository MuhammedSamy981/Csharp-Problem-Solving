using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpTotalExample
{
    partial class Employee
    {
        public Employee() : this(0, "Unknown", Position.Undefined, 6)
        { }

        public Employee(int id, string name, Position position, int s)
        {
            this.id = id;
            Name = name;
            Position = position;
            size = s;
            hours = new int[size];
        }

        public float CalculateAnnualSalary(float salary)
        {
            return CalculateSalary(salary);
        }

    }
}
