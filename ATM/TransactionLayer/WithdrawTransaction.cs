using ATM.Models;

namespace ATM.TransactionLayer
{
    public class WithdrawTransaction: Transaction
    {
        private readonly double amount;

        public WithdrawTransaction(double amount)
        {
            this.amount = amount;
        }

        public override void Execute(Account account)
        {
            account.Withdraw(this.amount);
        }
    }
}
