using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_3
{
    internal class Staff : Employee
    {
        public string Title { get; set; } = "";

        public override double CalculateBonus()
        {
            return 0.06 * Salary;
        }

        public override int CalculateVacation()
        {
            return YearsOfService >= 5 ? 4 : 3;
        }
    }
}
