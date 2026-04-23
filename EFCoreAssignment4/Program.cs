using EFCoreAssignment4.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreAssignment4
{
    internal class Program
    {
        static void Main(string[] args)
        {
           using AppDbContext dbContext = new AppDbContext();


            #region Part 02
            //Manager manager = new Manager()
            //{
            //    FullName = "Yuossef Mohamed",
            //    PhoneNumber = "010259874160",
            //    Email = "go@gmail.com",
            //    HireDate = DateTime.Now,
            //}
            //;

            //dbContext.Managers.Add(manager);
            //dbContext.SaveChanges();

            //#region Delete
            ////var reslut = dbContext.Managers.First(m => m.Id == 1);
            ////dbContext.Attach(reslut);
            ////dbContext.Remove(reslut);
            ////dbContext.SaveChanges();
            //#endregion

            //Branch branch = new Branch()
            //{
            //    Name = "yuosef",
            //    PhoneNumber = "01025896843",
            //    Address = "Badrashein",
            //    ManagerId = 1
            //};
            //dbContext.Add(branch);
            //dbContext.SaveChanges();
            #endregion


            #region Part 03
            //while (true)
            //{
            //    Console.WriteLine("\n===== MENU =====");
            //    Console.WriteLine("1. Add Customer");
            //    Console.WriteLine("2. Open Account");
            //    Console.WriteLine("3. Update Account Status");
            //    Console.WriteLine("4. Remove Account from Customer");
            //    Console.WriteLine("5. List Customers with Accounts");
            //    Console.WriteLine("0. Exit");

            //    Console.Write("Enter Choice: ");
            //    var choice = Console.ReadLine();

            //    switch (choice)
            //    {
            //        case "1":
            //            AddCustomer(dbContext);
            //            break;

            //        case "2":
            //            OpenAccount(dbContext);
            //            break;

            //        case "3":
            //            UpdateAccountStatus(dbContext);
            //            break;

            //        case "4":
            //            RemoveAccount(dbContext);
            //            break;

            //        case "5":
            //            ListCustomers(dbContext);
            //            break;

            //        case "0":
            //            return;

            //        default:
            //            Console.WriteLine("Invalid choice!");
            //            break;
            //    }

            //    Console.WriteLine("\nPress any key to return...");
            //    Console.ReadKey();
            //    Console.Clear();
            //}
            //static void AddCustomer(AppDbContext db)
            //{
            //    Console.Write("Full Name: ");
            //    var name = Console.ReadLine();

            //    Console.Write("National ID: ");
            //    var nationalId = Console.ReadLine();

            //    Console.Write("Date Of Birth (yyyy-mm-dd): ");
            //    DateTime.TryParse(Console.ReadLine(), out DateTime dob);

            //    Console.Write("Email: ");
            //    var email = Console.ReadLine();

            //    Console.Write("Phone: ");
            //    var phone = Console.ReadLine();

            //    Console.Write("Address: ");
            //    var address = Console.ReadLine();

            //    Console.Write("Type (Individual/Business): ");
            //    var type = Console.ReadLine();

            //    var customer = new Customer
            //    {
            //        FullName = name,
            //        Nationaild = nationalId,
            //        DateOfBirth = dob,
            //        Email = email,
            //        PhoneNumber = phone,
            //        Address = address,
            //        CustomerType = type
            //    };

            //    db.Customers.Add(customer);
            //    db.SaveChanges();

            //    Console.WriteLine("Customer Added!");
            //}

            //static void OpenAccount(AppDbContext db)
            //{
            //    //Console.Write("Account Number: ");
            //    //if (!int.TryParse(Console.ReadLine(), out int accNumber))
            //    //{
            //    //    Console.WriteLine("Invalid Account Number!");
            //    //    return;
            //    //}

            //    Console.Write("Account Type: ");
            //    var accountType = Console.ReadLine();

            //    Console.Write("Initial Balance: ");
            //    decimal.TryParse(Console.ReadLine(), out decimal balance);

            //    Console.Write("Branch Code: ");
            //    int.TryParse(Console.ReadLine(), out int branchCode);

            //    Console.Write("Customer Id: ");
            //    int.TryParse(Console.ReadLine(), out int customerId);

            //    Console.Write("Ownership Type (Primary / CoHolder): ");
            //    var ownershipType = Console.ReadLine();

            //    // 🔍 Check Branch
            //    var branch = db.Branches.Find(branchCode);
            //    if (branch == null)
            //    {
            //        Console.WriteLine("Branch not found!");
            //        return;
            //    }

            //    // 🔍 Check Customer
            //    var customer = db.Customers.Find(customerId);
            //    if (customer == null)
            //    {
            //        Console.WriteLine("Customer not found!");
            //        return;
            //    }

            //    // 🔥 Create Account
            //    var account = new Account
            //    {
            //       // AccountNumber = accNumber,
            //        AccountType = accountType,
            //        CurrentBalance = balance,
            //        BranchCode = branchCode,
            //        OpeingDate = DateTime.Now
            //    };

            //    // 🔥 Create AccountInfo (One-to-One)
            //    account.AccountInfo = new AccountInfo
            //    {
            //        OwnerShipType = ownershipType,
            //        OwnerShipStartDate = DateTime.Now,
            //        AccountStatus = "Active"
            //    };

            //    // 🔗 Link Customer ↔ Account (Many-to-Many أو Join Table عندك)
            //    account.Customer.Add(customer);

            //    db.Accounts.Add(account);

            //    db.SaveChanges();

            //    Console.WriteLine("Account Created Successfully!");
            //}
            //static void UpdateAccountStatus(AppDbContext db)
            //{
            //    Console.Write("Account Number: ");
            //    if (!int.TryParse(Console.ReadLine(), out int accNumber))
            //    {
            //        Console.WriteLine("Invalid Account Number!");
            //        return;
            //    }

            //    var account = db.Accounts
            //        .FirstOrDefault(a => a.AccountNumber == accNumber);

            //    if (account == null)
            //    {
            //        Console.WriteLine("Account not found!");
            //        return;
            //    }

            //    if (account.AccountInfo == null)
            //    {
            //        Console.WriteLine("Account Info not found!");
            //        return;
            //    }

            //    Console.WriteLine($"Current Status: {account.AccountInfo.AccountStatus}");
            //    Console.Write("Enter new status (Active / Suspended / Closed): ");
            //    var newStatus = Console.ReadLine();

            //    account.AccountInfo.AccountStatus = newStatus;

            //    db.SaveChanges();

            //    Console.WriteLine("Account Status Updated Successfully!");
            //}
            //static void RemoveAccount(AppDbContext db)
            //{
            //    Console.Write("Account Number: ");
            //    if (!int.TryParse(Console.ReadLine(), out int accNumber))
            //    {
            //        Console.WriteLine("Invalid Account Number!");
            //        return;
            //    }

            //    Console.Write("Customer Id: ");
            //    if (!int.TryParse(Console.ReadLine(), out int customerId))
            //    {
            //        Console.WriteLine("Invalid Customer Id!");
            //        return;
            //    }

            //    var account = db.Accounts
            //        .FirstOrDefault(a => a.AccountNumber == accNumber);

            //    var customer = db.Customers
            //        .FirstOrDefault(c => c.Id == customerId);

            //    if (account == null || customer == null)
            //    {
            //        Console.WriteLine("Account or Customer not found!");
            //        return;
            //    }

            //    // 🔥 Remove relationship only
            //    account.Customer.Remove(customer);

            //    db.SaveChanges();

            //    Console.WriteLine("Account removed from customer successfully!");
            //}
            //static void ListCustomers(AppDbContext db)
            //{
            //    var customers = db.Customers
            //        .Include(c => c.Account)
            //        .ThenInclude(a => a.AccountInfo)
            //        .ToList();

            //    foreach (var customer in customers)
            //    {
            //        Console.WriteLine("\n==============================");
            //        Console.WriteLine($"Customer Name: {customer.FullName}");
            //        Console.WriteLine($"Phone: {customer.PhoneNumber}");
            //        Console.WriteLine($"Email: {customer.Email}");
            //        Console.WriteLine($"Type: {customer.CustomerType}");
            //        Console.WriteLine("------------------------------");

            //        if (customer.Account == null || !customer.Account.Any())
            //        {
            //            Console.WriteLine("No Accounts Found!");
            //            continue;
            //        }

            //        foreach (var acc in customer.Account)
            //        {
            //            Console.WriteLine($"Account Number: {acc.AccountNumber}");
            //            Console.WriteLine($"Account Type: {acc.AccountType}");
            //            Console.WriteLine($"Balance: {acc.CurrentBalance}");
            //            Console.WriteLine($"Branch Code: {acc.BranchCode}");
            //            Console.WriteLine($"Opening Date: {acc.OpeingDate}");

            //            if (acc.AccountInfo != null)
            //            {
            //                Console.WriteLine($"Ownership Type: {acc.AccountInfo.OwnerShipType}");
            //                Console.WriteLine($"Account Status: {acc.AccountInfo.AccountStatus}");
            //                Console.WriteLine($"Ownership Start: {acc.AccountInfo.OwnerShipStartDate}");
            //            }

            //            Console.WriteLine("------------------------------");
            //        }
            //    }
            //} 
            #endregion



        }
    }
}
