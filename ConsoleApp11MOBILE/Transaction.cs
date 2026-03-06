using System;
using MobileBankingApp.Enums;

namespace MobileBankingApp.Models
{
    public class Transaction
    {
        public TransactionType Type { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime Date { get; private set; }
        public decimal BalanceAfterTransaction { get; private set; }
        public string Description { get; private set; }

        public Transaction(TransactionType type, decimal amount, decimal balanceAfter, string description = "")
        {
            Type = type;
            Amount = amount;
            Date = DateTime.Now;
            BalanceAfterTransaction = balanceAfter;
            Description = description;
        }

        public override string ToString()
        {
            return $"{Date:yyyy-MM-dd HH:mm:ss} | {Type,-12} | ${Amount,10:N2} | Balance: ${BalanceAfterTransaction,10:N2} | {Description}";
        }
    }
}