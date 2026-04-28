namespace ATM.Interface
{
    public interface IAtmService
    {
        public string InsertCard(int cardNumber);
        public string AuthenticatePin(string pin);
        public string Withdraw(double amount);
        public string Deposit(double amount);
        public string CheckBalance();
    }
}
