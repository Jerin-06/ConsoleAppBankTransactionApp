using System;
using System.Collections.Generic;
using BankTransactionApp.Models;
using BankTransactionApp.Services;

namespace BankTransactionApp
{
    class Program
    {
        // Main method
        static void Main(string[] args)
        {
            Dictionary<long, Customer> customers = new Dictionary<long, Customer>();

            while (true)
            {
                // Display menu
                Console.WriteLine("\n===== BANK TRANSACTION SYSTEM =====");
                Console.WriteLine("1. Add Customer");
                Console.WriteLine("2. Update Customer");
                Console.WriteLine("3. Change Account Status (Active / Inactive)");
                Console.WriteLine("4. Display All Customers");
                Console.WriteLine("5. Deposit Money");
                Console.WriteLine("6. Withdraw Money");
                Console.WriteLine("7. Transfer Money");
                Console.WriteLine("8. Exit");
                Console.Write("Enter Choice: ");

                try
                {
                    int choice = int.Parse(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            AdminService.AddCustomer(customers);
                            break;
                        case 2:
                            AdminService.UpdateCustomer(customers);
                            break;
                        case 3:
                            AdminService.ChangeAccountStatus(customers);
                            break;
                        case 4:
                            AdminService.DisplayAllCustomers(customers);
                            break;
                        case 5:
                            CustomerService.Deposit(customers);
                            break;
                        case 6:
                            CustomerService.Withdraw(customers);
                            break;
                        case 7:
                            CustomerService.Transfer(customers);
                            break;
                        case 8:
                            Console.WriteLine("Thank You!");
                            return;
                        default:
                            Console.WriteLine("Invalid Choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
    }
}
