using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace OPP
{
    class Program
    {
        static void Main(string[] args)
        {
            Examination examination = new Examination(2);
            examination.SetPatientName("Ahmed");
            examination.SetPatientAge(20);
            Console.WriteLine("Name: " + examination.GetPatientName() + "\nAge: " + examination.GetPatientAge() + "\nBill: " + examination.CalcBill());
            Accommodation accommodation = new Accommodation(1,2);
            accommodation.SetPatientName("Ahmed");
            accommodation.SetPatientAge(20);
            Console.WriteLine("\nName: " + accommodation.GetPatientName() + "\nAge: " + accommodation.GetPatientAge() + "\nBill: " + accommodation.CalcBill());
            Surgery surgery = new Surgery(1000,1,2);
            surgery.SetPatientName("Ahmed");
            surgery.SetPatientAge(20);
            Console.WriteLine("\nName: "+surgery.GetPatientName()+"\nAge: "+surgery.GetPatientAge()+"\nBill:"+surgery.CalcBill());
            Console.ReadKey();
        }
    }
}