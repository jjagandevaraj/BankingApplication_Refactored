using System;
using System.Collections.Generic;
using System.Text;

namespace BankingApplication_refactored.Models
{
    public class SavingsAccount : BankAccount
    {
        public decimal InterestRate { get; set; } // e.g., 0.05 = 5%

        public SavingsAccount(string holder, Currency currency, decimal interestRate)
            : base(holder, currency)
        {
            InterestRate = interestRate;
        }

        public void ApplyInterest()
        {
            decimal interest = Balance * InterestRate;
            Balance += interest;

            Console.WriteLine($"Interest applied: {interest} {AccountCurrency}. New balance: {Balance} {AccountCurrency}");
        }

        public override void DisplayAccountInfo()
        {
            base.DisplayAccountInfo();
            Console.WriteLine($"Interest Rate: {InterestRate * 100}%");
        }
    }

}
