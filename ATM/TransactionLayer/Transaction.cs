using ATM.Models;

namespace ATM.TransactionLayer
{
    public abstract class Transaction
    {
        public abstract void Execute(Account account);
    }
}
