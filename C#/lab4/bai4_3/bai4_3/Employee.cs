using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_3
{
    abstract class Employee : Person
    {
        public string Department { get; set; } = "";
        public double Salary { get; set; }
        public DateTime DateHired { get; set; }

        public int YearsOfService
        {
            get
            {
                DateTime today = DateTime.Today;
                int years = today.Year - DateHired.Year;
                if (DateHired.Date > today.AddYears(-years))
                {
                    years--;
                }
                return Math.Max(0, years);
            }
        }

        public abstract double CalculateBonus();
        public abstract int CalculateVacation();
    }
}
