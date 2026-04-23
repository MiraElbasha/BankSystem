using BankSystem.Data;
using BankSystem.Models;
using System;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BankSystem
{
    class Program
    {
        static void Main()
        {
            using var context = new BankDbContext();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. Add Customer");
                Console.WriteLine("2. Open Account");
                Console.WriteLine("3. Update Account Status");
                Console.WriteLine("4. Remove Account");
                Console.WriteLine("5. List Customers");
                Console.WriteLine("0. Exit");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddCustomer(context); break;
                    case "2": OpenAccount(context); break;
                    case "3": UpdateStatus(context); break;
                    case "4": RemoveAccount(context); break;
                    case "5": ListCustomers(context); break;
                    case "0": return;
                }

                Console.WriteLine("Press any key...");
                Console.ReadKey();
            }
        }

        static void AddCustomer(BankDbContext context)
        {
            var customer = new Customer();

            Console.Write("Name: ");
            customer.FullName = Console.ReadLine();

            Console.Write("National ID: ");
            customer.NationalId = Console.ReadLine();

            Console.Write("DOB: ");
            customer.DateOfBirth = DateTime.Parse(Console.ReadLine());

            context.Customers.Add(customer);
            context.SaveChanges();
        }


        static void OpenAccount(BankDbContext context)
        {
            Console.Write("Account Number: ");
            var accNum = Console.ReadLine();

            Console.Write("Branch Code: ");
            var branchCode = Console.ReadLine();

            var branch = context.Branches.Find(branchCode);
            if (branch == null)
            {
                Console.WriteLine("Branch not found!");
                return;
            }

            var account = new Account
            {
                AccountNumber = accNum,
                BranchCode = branchCode,
                OpeningDate = DateTime.Now
            };

            context.Accounts.Add(account);
            context.SaveChanges();
        }

        static void UpdateStatus(BankDbContext context)
        {
            Console.Write("Account Number: ");
            var acc = Console.ReadLine();

            Console.Write("Customer Id: ");
            int custId = int.Parse(Console.ReadLine());

            var ca = context.CustomerAccounts
                .FirstOrDefault(x => x.AccountNumber == acc && x.CustomerId == custId);

            if (ca != null)
            {
                ca.AccountStatus = ca.AccountStatus == "Active" ? "Inactive" : "Active";
                context.SaveChanges();
            }
        }


        static void RemoveAccount(BankDbContext context)
        {
            Console.Write("Account Number: ");
            var acc = Console.ReadLine();

            Console.Write("Customer Id: ");
            int custId = int.Parse(Console.ReadLine());

            var ca = context.CustomerAccounts
                .FirstOrDefault(x => x.AccountNumber == acc && x.CustomerId == custId);

            if (ca != null)
            {
                context.CustomerAccounts.Remove(ca);
                context.SaveChanges();
            }
        }

        static void ListCustomers(BankDbContext context)
        {
            var customers = context.Customers
                .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
                .ToList();

            foreach (var c in customers)
            {
                Console.WriteLine($"Customer: {c.FullName}");

                foreach (var acc in c.CustomerAccounts)
                {
                    Console.WriteLine($" - Account: {acc.Account.AccountNumber}");
                }
            }
        }
    }

}
