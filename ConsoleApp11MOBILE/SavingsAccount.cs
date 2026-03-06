using MobileBankingApp.Models;

namespace MobileBankingApp.Accounts
{
    public class SavingsAccount : BankAccount
    {
        public override decimal DailyWithdrawalLimit => 10000;

        public SavingsAccount(string accountHolderName, string mobileNumber, string pin, decimal initialDeposit)
            : base(accountHolderName, mobileNumber, pin, initialDeposit)
        {
        }

        public override bool Withdraw(decimal amount)
        {
            return PerformWithdrawal(amount);
        }
    }
}