using System;
using System.Collections.Generic;
using BankTransactionApp.Models;

namespace BankTransactionApp.Services
{
    // Customer operations
    public static class CustomerService
    {
        // Deposit money (only if account is active)
        public static void Deposit(Dictionary<long, Customer> customers)
        {
            Console.Write("Enter Account Number: ");
            long accNo = long.Parse(Console.ReadLine());

            if (!customers.ContainsKey(accNo) || !customers[accNo].IsActive)
            {
                Console.WriteLine("Account not found or inactive");
                return;
            }

            Console.Write("Enter Amount: ");
            double amount = double.Parse(Console.ReadLine());

            // PAN required for amount > 50,000
            if (amount > 50000)
            {
                Console.Write("Enter PAN Number: ");
                Console.ReadLine();
            }

            customers[accNo].Balance += amount;
            Console.WriteLine("Amount Deposited Successfully");
        }

        // Withdraw money (only if account is active)
        public static void Withdraw(Dictionary<long, Customer> customers)
        {
            Console.Write("Enter Account Number: ");
            long accNo = long.Parse(Console.ReadLine());

            if (!customers.ContainsKey(accNo) || !customers[accNo].IsActive)
            {
                Console.WriteLine("Account not found or inactive");
                return;
            }

            Customer c = customers[accNo];
            double availableBalance = c.Balance - c.MinimumBalance;

            Console.Write("Enter Amount: ");
            double amount = double.Parse(Console.ReadLine());

            if (amount > availableBalance)
            {
                Console.WriteLine("Insufficient funds..!!!");
                return;
            }

            c.Balance -= amount;
            Console.WriteLine("Withdrawal Successful");
        }

        // Transfer money (both accounts must be active)
        public static void Transfer(Dictionary<long, Customer> customers)
        {
            Console.Write("From Account: ");
            long fromAcc = long.Parse(Console.ReadLine());

            Console.Write("To Account: ");
            long toAcc = long.Parse(Console.ReadLine());

            if (!customers.ContainsKey(fromAcc) || !customers.ContainsKey(toAcc) ||
                !customers[fromAcc].IsActive || !customers[toAcc].IsActive)
            {
                Console.WriteLine("One or both accounts are invalid or inactive");
                return;
            }

            Console.Write("Enter Amount: ");
            double amount = double.Parse(Console.ReadLine());

            customers[fromAcc].Balance -= amount;
            customers[toAcc].Balance += amount;

            Console.WriteLine("Transferred Amount Successfully");
        }
    }
}
