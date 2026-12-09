using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_1
{
    internal class SavingAccount : Account
    {
        public double Rate { get; set; }
        public SavingAccount(double initialize, double rate) : base(initialize)
        {
            Rate = rate;
        }
        public double GetInterest()
        {
            return balance * Rate;
        }
    }
}
