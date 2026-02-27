using System;
using System.Collections.Generic;
using System.Text;

namespace BankingApplication_refactored.Models
{
    public class BankAccount : IBankAccount
    {
        public string AccountHolder { get; set; }
        public decimal Balance { get; protected set; }
        public Currency AccountCurrency { get; set; }

        public BankAccount(string holder, Currency currency)
        {
            AccountHolder = holder;
            AccountCurrency = currency;
            Balance = 0;
        }

        public virtual void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be positive.");
                return;
            }

            Balance += amount;
            Console.WriteLine($"Deposited {amount} {AccountCurrency}. New balance: {Balance} {AccountCurrency}");
        }

        public virtual void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be positive.");
                return;
            }

            if (amount > Balance)
            {
                Console.WriteLine("Insufficient funds.");
                return;
            }

            Balance -= amount;
            Console.WriteLine($"Withdrew {amount} {AccountCurrency}. New balance: {Balance} {AccountCurrency}");
        }

        public decimal GetBalance() => Balance;

        public virtual void DisplayAccountInfo()
        {
            Console.WriteLine($"Account Holder: {AccountHolder}");
            Console.WriteLine($"Balance: {Balance} {AccountCurrency}");
        }
    }

}
