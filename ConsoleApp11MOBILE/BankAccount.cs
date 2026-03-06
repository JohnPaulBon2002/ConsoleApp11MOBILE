using System;
using System.Collections.Generic;
using MobileBankingApp.Enums;
using MobileBankingApp.Models;

namespace MobileBankingApp.Models
{
    public abstract class BankAccount
    {
        private decimal _balance;
        private string _pin;
        private List<Transaction> _transactions;
        private DateTime _lastWithdrawalDate;
        private decimal _dailyWithdrawnAmount;
        private bool _isLocked;
        private int _failedLoginAttempts;

        public string AccountNumber { get; private set; }
        public string MobileNumber { get; private set; }
        public string AccountHolderName { get; private set; }
        public string AccountType => GetType().Name.Replace("Account", "");

        protected decimal Balance
        {
            get => _balance;
            set => _balance = value;
        }

        public bool IsLocked => _isLocked;
        public DateTime CreatedDate { get; private set; }

        public abstract decimal DailyWithdrawalLimit { get; }

        protected BankAccount(string accountHolderName, string mobileNumber, string pin, decimal initialDeposit)
        {
            AccountNumber = mobileNumber;
            MobileNumber = mobileNumber;
            AccountHolderName = accountHolderName;
            _pin = pin;
            _balance = initialDeposit;
            _transactions = new List<Transaction>();
            _lastWithdrawalDate = DateTime.MinValue;
            _dailyWithdrawnAmount = 0;
            _isLocked = false;
            _failedLoginAttempts = 0;
            CreatedDate = DateTime.Now;
            RecordTransaction(TransactionType.InitialDeposit, initialDeposit, _balance, "Account Opening");
        }

        public bool ValidatePIN(string inputPin)
        {
            if (_isLocked)
            {
                Console.WriteLine("Account is locked due to multiple failed login attempts.");
                return false;
            }

            if (_pin == inputPin)
            {
                _failedLoginAttempts = 0;
                return true;
            }
            else
            {
                _failedLoginAttempts++;
                if (_failedLoginAttempts >= 3)
                {
                    _isLocked = true;
                    Console.WriteLine("Account has been locked due to 3 failed login attempts.");
                }
                else
                {
                    Console.WriteLine($"Invalid PIN. Attempt {_failedLoginAttempts} of 3.");
                }
                return false;
            }
        }

        private void ResetDailyLimitIfNewDay()
        {
            if (_lastWithdrawalDate.Date != DateTime.Now.Date)
            {
                _dailyWithdrawnAmount = 0;
                _lastWithdrawalDate = DateTime.Now;
            }
        }

        public decimal GetAvailableDailyLimit()
        {
            ResetDailyLimitIfNewDay();
            return DailyWithdrawalLimit - _dailyWithdrawnAmount;
        }

        public bool Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Error: Deposit amount must be positive.");
                return false;
            }

            if (amount > 50000)
            {
                Console.WriteLine("Error: Maximum deposit per transaction is $50,000.");
                return false;
            }

            _balance += amount;
            RecordTransaction(TransactionType.Deposit, amount, _balance);
            Console.WriteLine($"Successfully deposited ${amount:N2}");
            return true;
        }

        public abstract bool Withdraw(decimal amount);

        protected bool PerformWithdrawal(decimal amount)
        {
            ResetDailyLimitIfNewDay();

            if (amount <= 0)
            {
                Console.WriteLine("Error: Withdrawal amount must be positive.");
                return false;
            }

            if (amount > _balance)
            {
                Console.WriteLine("Error: Insufficient balance.");
                return false;
            }

            if (amount > GetAvailableDailyLimit())
            {
                Console.WriteLine($"Error: Exceeds daily withdrawal limit. Available: ${GetAvailableDailyLimit():N2}");
                return false;
            }

            _balance -= amount;
            _dailyWithdrawnAmount += amount;
            _lastWithdrawalDate = DateTime.Now;

            RecordTransaction(TransactionType.Withdrawal, amount, _balance);
            Console.WriteLine($"Successfully withdrawn ${amount:N2}");
            return true;
        }

        public void ShowBalance()
        {
            Console.WriteLine($"Current Balance: ${Balance:N2}");
            Console.WriteLine($"Available Daily Withdrawal Limit: ${GetAvailableDailyLimit():N2}");
        }

        protected void RecordTransaction(TransactionType type, decimal amount, decimal balanceAfter, string description = "")
        {
            _transactions.Add(new Transaction(type, amount, balanceAfter, description));
        }

        public List<Transaction> GetTransactionHistory()
        {
            return new List<Transaction>(_transactions);
        }

        public bool TransferTo(BankAccount recipient, decimal amount)
        {
            if (recipient == null)
            {
                Console.WriteLine("Error: Recipient account not found.");
                return false;
            }

            if (recipient.AccountNumber == this.AccountNumber)
            {
                Console.WriteLine("Error: Cannot transfer to the same account.");
                return false;
            }

            ResetDailyLimitIfNewDay();

            if (amount <= 0)
            {
                Console.WriteLine("Error: Transfer amount must be positive.");
                return false;
            }

            if (amount > _balance)
            {
                Console.WriteLine("Error: Insufficient balance for transfer.");
                return false;
            }

            if (amount > GetAvailableDailyLimit())
            {
                Console.WriteLine($"Error: Exceeds daily withdrawal limit. Available: ${GetAvailableDailyLimit():N2}");
                return false;
            }

            _balance -= amount;
            _dailyWithdrawnAmount += amount;
            recipient._balance += amount;

            RecordTransaction(TransactionType.Transfer, amount, _balance, $"To: {recipient.AccountNumber}");
            recipient.RecordTransaction(TransactionType.Transfer, amount, recipient._balance, $"From: {this.AccountNumber}");

            Console.WriteLine($"Successfully transferred ${amount:N2} to {recipient.AccountHolderName} ({recipient.AccountNumber})");
            return true;
        }

        public void DisplayAccountInfo()
        {
            Console.WriteLine("Account Information");
            Console.WriteLine($"Account Number: {AccountNumber}");
            Console.WriteLine($"Mobile Number: {MobileNumber}");
            Console.WriteLine($"Account Holder: {AccountHolderName}");
            Console.WriteLine($"Account Type: {AccountType}");
            Console.WriteLine($"Status: {(_isLocked ? "LOCKED" : "Active")}");
            Console.WriteLine($"Created: {CreatedDate:yyyy-MM-dd}");
            ShowBalance();
        }
    }
}