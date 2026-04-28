namespace ATM.Models
{
    public class Account
    {
        public double Balance;

        public Account(double  amount)
        {
            Balance = amount;
        }

        public void Deposit(double amount)
        {
            Balance += amount;
        }

        public void Withdraw(double amount)
        {
            if (amount > Balance )
            {
                throw new InvalidOperationException("Insufficient funds.");
            }
            Balance -= amount;
        }
        public double GetBalance()
        {
            return Balance;
        }
    }
}
