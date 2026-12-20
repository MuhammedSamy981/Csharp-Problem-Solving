using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace OPP
{
    class Examination:Patient
    {
        private string patientName;
        private int patientAge;
        private int numberOfExaminations;

        public Examination(int numberOfExaminations)
        {
            this.numberOfExaminations = numberOfExaminations;
        }

        public virtual int CalcBill()
        {
            return 50 * numberOfExaminations;
        }

        public void SetPatientName(string name)
        {
            if (name.Length > 2)
                patientName = name;
            else Console.WriteLine("Please, enter your name correctly :");
        }

        public string GetPatientName()
        {
            return patientName;
        }

        public void SetPatientAge(int age)
        {
            if (age > 0)
                patientAge = age;
            else Console.WriteLine("Please, enter your age correctly :");
        }

        public int GetPatientAge()
        {
            return patientAge;
        }
    }
}
