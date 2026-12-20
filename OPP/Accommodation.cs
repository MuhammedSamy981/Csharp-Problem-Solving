using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace OPP
{
    class Accommodation : Examination
    {
        private int numberOfDays;  
              
        public Accommodation(int numberOfDays,int numberOfExaminations):base(numberOfExaminations)
        {
            this.numberOfDays = numberOfDays;
        }

        public override int CalcBill()
        {
            return base.CalcBill() + 300 * numberOfDays;
        }
    }
}
