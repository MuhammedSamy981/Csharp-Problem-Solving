using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace OPP
{
    interface Patient
    {
        void SetPatientName(string name);
        string GetPatientName();
        void SetPatientAge(int age);
        int GetPatientAge();
    }
}
