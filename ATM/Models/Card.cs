namespace ATM.Models
{
    public class Card
    {
        public int CardNumber { get; set; }
        public string Pin { get; set; } = string.Empty;

        public Account LinkedAccount { get; set; } = new Account(0);

        public bool ValidatePin(string inputPin)
        {
            return this.Pin == inputPin;
        }
    }
}
