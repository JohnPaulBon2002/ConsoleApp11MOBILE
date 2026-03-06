using MobileBankingApp.Models;

namespace MobileBankingApp.Accounts
{
    public class PremiumAccount : BankAccount
    {
        public override decimal DailyWithdrawalLimit => 50000;

        public PremiumAccount(string accountHolderName, string mobileNumber, string pin, decimal initialDeposit)
            : base(accountHolderName, mobileNumber, pin, initialDeposit)
        {
        }

        public override bool Withdraw(decimal amount)
        {
            return PerformWithdrawal(amount);
        }
    }
}