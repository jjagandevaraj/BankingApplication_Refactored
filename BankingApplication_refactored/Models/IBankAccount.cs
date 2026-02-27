using System;
using System.Collections.Generic;
using System.Text;

namespace BankingApplication_refactored.Models
{
    public interface IBankAccount
    {
        void Deposit(decimal amount);
        void Withdraw(decimal amount);
        decimal GetBalance();
        void DisplayAccountInfo();
    }

}
