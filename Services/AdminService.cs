using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using BankTransactionApp.Models;
using BankTransactionApp.Utilities;

namespace BankTransactionApp.Services
{
    // Administrator operations
    public static class AdminService
    {
        // Add new customer
        public static void AddCustomer(Dictionary<long, Customer> customers)
        {
            Customer c = new Customer();

            c.AccountNo = BankUtils.GenerateAccountNumber();
            c.AtmPin = BankUtils.GenerateAtmPin();
            c.IsActive = true; // Active by default

            Console.Write("Customer Name: ");
            c.CustomerName = Console.ReadLine();

            Console.Write("Account Type (Savings/Current): ");
            c.AccountType = Console.ReadLine();

            Console.Write("Balance: ");
            c.Balance = double.Parse(Console.ReadLine());

            Console.Write("Minimum Balance: ");
            c.MinimumBalance = double.Parse(Console.ReadLine());

            // Mobile number validation (10 digits)
            string phone;
            do
            {
                Console.Write("Enter Mobile Number (10 digits): ");
                phone = Console.ReadLine();

                if (!Regex.IsMatch(phone, @"^\d{10}$"))
                    Console.WriteLine("Invalid Mobile Number");

            } while (!Regex.IsMatch(phone, @"^\d{10}$"));

            c.MobileNumber = phone;

            Console.Write("Email ID: ");
            c.EmailId = Console.ReadLine();

            customers.Add(c.AccountNo, c);

            Console.WriteLine("\nCustomer Added Successfully!");
            Console.WriteLine("Account No : " + c.AccountNo);
            Console.WriteLine("ATM PIN   : " + c.AtmPin);
            Console.WriteLine("Status    : ACTIVE");
        }

        // Update customer details
        public static void UpdateCustomer(Dictionary<long, Customer> customers)
        {
            Console.Write("Enter Account Number: ");
            long accNo = long.Parse(Console.ReadLine());

            if (customers.ContainsKey(accNo))
            {
                Console.Write("Enter New Mobile Number: ");
                customers[accNo].MobileNumber = Console.ReadLine();

                Console.Write("Enter New Email ID: ");
                customers[accNo].EmailId = Console.ReadLine();

                Console.WriteLine("Customer Updated Successfully");
            }
            else
            {
                Console.WriteLine("Account number not found..!!!");
            }
        }

        // Activate / Deactivate account
        public static void ChangeAccountStatus(Dictionary<long, Customer> customers)
        {
            Console.Write("Enter Account Number: ");
            long accNo = long.Parse(Console.ReadLine());

            if (customers.ContainsKey(accNo))
            {
                Console.WriteLine("1. Activate Account");
                Console.WriteLine("2. Deactivate Account");
                Console.Write("Enter choice: ");
                int choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    customers[accNo].IsActive = true;
                    Console.WriteLine("Account Activated Successfully");
                }
                else if (choice == 2)
                {
                    customers[accNo].IsActive = false;
                    Console.WriteLine("Account Deactivated Successfully");
                }
                else
                {
                    Console.WriteLine("Invalid choice");
                }
            }
            else
            {
                Console.WriteLine("Account number not found..!!!");
            }
        }

        // Display all customers
        public static void DisplayAllCustomers(Dictionary<long, Customer> customers)
        {
            if (customers.Count == 0)
            {
                Console.WriteLine("No Customers Found");
                return;
            }

            foreach (Customer c in customers.Values)
            {
                Console.WriteLine("\n------------------------------");
                Console.WriteLine("Account No : " + c.AccountNo);
                Console.WriteLine("Name       : " + c.CustomerName);
                Console.WriteLine("Balance    : " + c.Balance);
                Console.WriteLine("Status     : " + (c.IsActive ? "ACTIVE" : "INACTIVE"));
            }
        }
    }
}
