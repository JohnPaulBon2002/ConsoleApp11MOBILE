using System;
using System.Collections.Generic;
using System.Linq;
using MobileBankingApp.Models;
using MobileBankingApp.Accounts;
using MobileBankingApp.Validators;

namespace MobileBankingApp.Services
{
    public class BankSystem
    {
        private List<BankAccount> accounts;
        private BankAccount currentUser;

        public BankSystem()
        {
            accounts = new List<BankAccount>();
        }

        public void CreateAccount()
        {
            Console.Clear();
            Console.WriteLine("CREATE NEW ACCOUNT");
            Console.WriteLine();

            string name;
            while (true)
            {
                Console.Write("Enter Full Name: ");
                name = Console.ReadLine();

                if (!InputValidator.IsValidFullName(name, out string error))
                {
                    Console.WriteLine(error);
                    Console.WriteLine();
                    continue;
                }

                if (IsNameExists(name))
                {
                    Console.WriteLine("Error: An account with this name already exists.");
                    Console.WriteLine();
                    continue;
                }

                break;
            }

            string mobileNumber;
            while (true)
            {
                Console.Write("Enter 11-digit Mobile Number: ");
                mobileNumber = Console.ReadLine()?.Trim();

                if (!InputValidator.IsValidMobileNumber(mobileNumber, out string error))
                {
                    Console.WriteLine(error);
                    Console.WriteLine();
                    continue;
                }

                if (IsMobileNumberExists(mobileNumber))
                {
                    Console.WriteLine("Error: This mobile number is already registered.");
                    Console.WriteLine();
                    continue;
                }

                break;
            }

            string pin;
            int pinAttempts = 0;
            while (true)
            {
                Console.Write("Enter 4-digit PIN: ");
                pin = Console.ReadLine();

                if (InputValidator.IsValidPIN(pin, out string error))
                {
                    break;
                }

                Console.WriteLine(error);
                pinAttempts++;

                if (pinAttempts >= 3)
                {
                    Console.WriteLine("Error: Too many invalid PIN attempts. Account creation cancelled.");
                    Console.WriteLine("Please try again later.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine($"Attempts remaining: {3 - pinAttempts}");
                Console.WriteLine();
            }

            decimal initialDeposit;
            while (true)
            {
                Console.Write("Enter Initial Deposit (Minimum $500): ");
                string depositInput = Console.ReadLine();

                if (!InputValidator.IsValidAmount(depositInput, out initialDeposit, out string error))
                {
                    Console.WriteLine(error);
                    Console.WriteLine();
                    continue;
                }

                if (initialDeposit < 500)
                {
                    Console.WriteLine("Error: Minimum initial deposit is $500.");
                    Console.WriteLine();
                    continue;
                }

                if (initialDeposit > 50000)
                {
                    Console.WriteLine("Error: Maximum initial deposit is $50,000 per transaction.");
                    Console.WriteLine();
                    continue;
                }

                break;
            }

            Console.WriteLine();
            Console.WriteLine("Select Account Type:");
            Console.WriteLine("1. Savings Account (Daily Limit: $10,000)");
            Console.WriteLine("2. Premium Account (Daily Limit: $50,000)");
            Console.Write("Choice (1-2): ");

            string typeChoice = Console.ReadLine()?.Trim();
            BankAccount newAccount;

            switch (typeChoice)
            {
                case "1":
                    newAccount = new SavingsAccount(name, mobileNumber, pin, initialDeposit);
                    break;
                case "2":
                    newAccount = new PremiumAccount(name, mobileNumber, pin, initialDeposit);
                    break;
                default:
                    Console.WriteLine("Invalid choice. Defaulting to Savings Account.");
                    newAccount = new SavingsAccount(name, mobileNumber, pin, initialDeposit);
                    break;
            }

            accounts.Add(newAccount);

            Console.WriteLine();
            Console.WriteLine("Account created successfully!");
            Console.WriteLine($"Account Holder: {newAccount.AccountHolderName}");
            Console.WriteLine($"Mobile Number:  {newAccount.MobileNumber}");
            Console.WriteLine($"Account Number: {newAccount.AccountNumber}");
            Console.WriteLine($"Account Type:   {newAccount.AccountType}");
            Console.WriteLine($"Initial Balance: ${initialDeposit:N2}");
        }

        public bool Login()
        {
            Console.Clear();
            Console.WriteLine("LOGIN");
            Console.WriteLine();

            string mobileNumber;
            while (true)
            {
                Console.Write("Enter 11-digit Mobile Number: ");
                mobileNumber = Console.ReadLine()?.Trim();

                if (InputValidator.IsValidMobileNumber(mobileNumber, out string error))
                {
                    break;
                }
                Console.WriteLine(error);
                Console.WriteLine();
            }

            var account = accounts.FirstOrDefault(a => a.MobileNumber == mobileNumber);

            if (account == null)
            {
                Console.WriteLine("Error: Account not found.");
                return false;
            }

            if (account.IsLocked)
            {
                Console.WriteLine("Error: Account is locked. Please contact bank support.");
                return false;
            }

            int attempts = 0;
            while (attempts < 3)
            {
                Console.Write("Enter 4-digit PIN: ");
                string pin = Console.ReadLine();

                if (!InputValidator.IsValidPIN(pin, out string error))
                {
                    Console.WriteLine(error);
                    attempts++;
                    if (attempts < 3)
                    {
                        Console.WriteLine($"Attempts remaining: {3 - attempts}");
                    }
                    continue;
                }

                if (account.ValidatePIN(pin))
                {
                    currentUser = account;
                    Console.WriteLine();
                    Console.WriteLine($"Welcome back, {account.AccountHolderName}!");
                    return true;
                }

                attempts++;
                if (attempts < 3 && !account.IsLocked)
                {
                    Console.WriteLine($"Attempts remaining: {3 - attempts}");
                }
            }

            return false;
        }

        public void Deposit()
        {
            Console.Write("Enter deposit amount: $");
            string amountInput = Console.ReadLine();

            if (!InputValidator.IsValidAmount(amountInput, out decimal amount, out string error))
            {
                Console.WriteLine(error);
                return;
            }

            if (amount > 50000)
            {
                Console.WriteLine("Error: Maximum deposit per transaction is $50,000.");
                return;
            }

            currentUser.Deposit(amount);
        }

        public void Withdraw()
        {
            Console.Write("Enter withdrawal amount: $");
            string amountInput = Console.ReadLine();

            if (!InputValidator.IsValidAmount(amountInput, out decimal amount, out string error))
            {
                Console.WriteLine(error);
                return;
            }

            currentUser.Withdraw(amount);
        }

        public void Transfer()
        {
            string recipientMobileNum;
            while (true)
            {
                Console.Write("Enter recipient 11-digit mobile number: ");
                recipientMobileNum = Console.ReadLine()?.Trim();

                if (InputValidator.IsValidMobileNumber(recipientMobileNum, out string error))
                {
                    break;
                }
                Console.WriteLine(error);
                Console.WriteLine();
            }

            var recipient = accounts.FirstOrDefault(a => a.MobileNumber == recipientMobileNum);

            if (recipient == null)
            {
                Console.WriteLine("Error: Recipient account not found.");
                return;
            }

            if (recipient.AccountNumber == currentUser.AccountNumber)
            {
                Console.WriteLine("Error: Cannot transfer to your own account.");
                return;
            }

            if (recipient.IsLocked)
            {
                Console.WriteLine("Error: Cannot transfer to this account.");
                Console.WriteLine("Reason: Recipient account is locked.");
                return;
            }

            Console.WriteLine($"Recipient: {recipient.AccountHolderName}");

            decimal amount;
            while (true)
            {
                Console.Write("Enter amount to transfer: $");
                string amountInput = Console.ReadLine();

                if (!InputValidator.IsValidAmount(amountInput, out amount, out string error))
                {
                    Console.WriteLine(error);
                    Console.WriteLine();
                    continue;
                }
                break;
            }

            currentUser.TransferTo(recipient, amount);
        }

        private bool IsMobileNumberExists(string mobileNumber)
        {
            return accounts.Any(a => a.MobileNumber == mobileNumber);
        }

        private bool IsNameExists(string fullName)
        {
            return accounts.Any(a =>
                a.AccountHolderName.Equals(fullName, StringComparison.OrdinalIgnoreCase));
        }

        public void Logout()
        {
            if (currentUser != null)
            {
                Console.WriteLine();
                Console.WriteLine($"Goodbye, {currentUser.AccountHolderName}.");
                currentUser = null;
            }
        }

        public bool IsLoggedIn => currentUser != null;
        public BankAccount CurrentUser => currentUser;

        public void ShowTransactionHistory()
        {
            var transactions = currentUser.GetTransactionHistory();

            Console.WriteLine();
            Console.WriteLine("TRANSACTION HISTORY");
            Console.WriteLine(new string('=', 100));
            Console.WriteLine($"{"Date",-20} | {"Type",-12} | {"Amount",-12} | {"Balance",-12} | Description");
            Console.WriteLine(new string('-', 100));

            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions found.");
            }
            else
            {
                foreach (var transaction in transactions)
                {
                    Console.WriteLine(transaction);
                }
            }

            Console.WriteLine(new string('=', 100));
            Console.WriteLine($"Total Transactions: {transactions.Count}");
        }

        public void ListAllAccounts()
        {
            Console.WriteLine();
            Console.WriteLine("ALL ACCOUNTS");
            Console.WriteLine(new string('=', 50));
            foreach (var account in accounts)
            {
                string status = account.IsLocked ? "[LOCKED]" : "[ACTIVE]";
                Console.WriteLine($"{account.MobileNumber} | {account.AccountHolderName,-20} | {account.AccountType,-10} {status}");
            }
        }

        public BankAccount FindAccount(string mobileNumber)
        {
            return accounts.FirstOrDefault(a => a.MobileNumber == mobileNumber);
        }

        internal List<BankAccount> GetAccounts() => accounts;
    }
}