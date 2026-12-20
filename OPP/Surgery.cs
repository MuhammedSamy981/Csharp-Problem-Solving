using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace OPP
{
    class Surgery : Accommodation
    {
        private int surgeryCost;

        public Surgery(int surgeryCost,int numberOfDays,int numberOfExaminations):base(numberOfDays,numberOfExaminations)
        {
            this.surgeryCost = surgeryCost;
        }

        public override int CalcBill()
        {
            return base.CalcBill() + surgeryCost;
        }
    }
}
