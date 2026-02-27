using BankingApplication_refactored.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankingApplication_refactored
{
    class Program
    {
        static void Main(string[] args)
        {
            IBankAccount account = new SavingsAccount("Jagan", Currency.GBP, 0.03m);

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n--- Sigma Bank ---");
                account.DisplayAccountInfo();
                Console.WriteLine("\r");
                Console.WriteLine("1. Deposit");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. View Balance");
                Console.WriteLine("4. Apply Interest");
                Console.WriteLine("5. Account Info");
                Console.WriteLine("6. Exit");

                Console.WriteLine("\r");

                Console.Write("Choose an option: ");

                //Accept user input for menu choice
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter deposit amount: ");
                        decimal dep = Convert.ToDecimal(Console.ReadLine());
                        account.Deposit(dep);
                        break;

                    case "2":
                        Console.Write("Enter withdrawal amount: ");
                        decimal wd = Convert.ToDecimal(Console.ReadLine());
                        account.Withdraw(wd);
                        break;

                    case "3":
                        Console.WriteLine($"Current Balance: {account.GetBalance()}");
                        break;

                    case "4":
                        if (account is SavingsAccount sa)
                            sa.ApplyInterest();
                        break;

                    case "5":
                        account.DisplayAccountInfo();
                        break;

                    case "6":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }

}
