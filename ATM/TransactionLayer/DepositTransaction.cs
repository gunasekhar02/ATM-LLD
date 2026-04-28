using ATM.Models;

namespace ATM.TransactionLayer
{
    public class DepositTransaction: Transaction
    {
        private readonly double amount;

        public DepositTransaction(double amount)
        {
            this.amount = amount;
        }

        public override void Execute(Account account)
        {
            account.Deposit(this.amount);
        }
    }
}
