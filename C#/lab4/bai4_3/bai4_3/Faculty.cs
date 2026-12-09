using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_3
{
     abstract class Faculty : Employee
     {
        public string OfficeHours { get; set; } = "";
        public string Rank { get; set; } = "";

        public override double CalculateBonus()
        {
            return 1000 + 0.05 * Salary;
        }

        public override int CalculateVacation()
        {
            int weeks = YearsOfService > 3 ? 5 : 4;
            if (string.Equals(Rank, "Senior Lecturer", StringComparison.OrdinalIgnoreCase))
            {
                weeks += 1;
            }
            return weeks;
        }
    }
}
