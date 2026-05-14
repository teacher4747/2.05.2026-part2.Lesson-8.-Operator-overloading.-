using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace _2._05._2026__part2_
{
    public class Credit
    {
        private string fullName;
        private double amount;
        private static double interestRate = 0.10; // 10% годовых

        public Credit(string fullName, double amount)
        {
            this.fullName = fullName;
            this.amount = amount;
        }

        // Перегрузка оператора - (вычитание суммы платежа из суммы кредита)
        public static Credit operator -(Credit c, double payment)
        {
            c.amount -= payment;
            return c;
        }

        public static double GetInterestRate()
        {
            return interestRate;
        }

        public override string ToString()
        {
            return $"{fullName}, остаток кредита: {amount:F2}";
        }

        public double Amount { get { return amount; } }
        public string FullName { get { return fullName; } }
    }
}
