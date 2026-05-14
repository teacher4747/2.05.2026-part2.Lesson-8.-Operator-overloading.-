using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace _2._05._2026__part2_
{
    public class Deposit
    {
        private string fullName;
        private double amount;
        private static double interestRate = 0.05; // 5% годовых (пример)

        public Deposit(string fullName, double amount)
        {
            this.fullName = fullName;
            this.amount = amount;
        }

        // Перегрузка оператора ++ (увеличение суммы на процентную ставку)
        public static Deposit operator ++(Deposit d)
        {
            d.amount += d.amount * interestRate;
            return d;
        }

        // Статический метод, возвращающий процентную ставку
        public static double GetInterestRate()
        {
            return interestRate;
        }

        public override string ToString()
        {
            return $"{fullName}, сумма вклада: {amount:F2}";
        }

        public double Amount { get { return amount; } }
        public string FullName { get { return fullName; } }
    }
}