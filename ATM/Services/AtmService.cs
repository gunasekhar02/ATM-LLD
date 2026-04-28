using System;
using ATM.Interface;
using ATM.Models;
using ATM.TransactionLayer;

namespace ATM.Services
{
    public class AtmService:IAtmService
    {
        Dictionary<string, Card> _cards = new();
        public Card _currentCard;
        public int _pinAttempts;
        public AtmService() {  
            var account1 = new Account(1000);
            var card1 = new Card
            {
                CardNumber = 123456,
                Pin = "1234",
                LinkedAccount = account1
            };
            _cards[card1.CardNumber.ToString()] = card1;
        }

        public string InsertCard(int cardNumber)
        {
            if (_cards.ContainsKey(cardNumber.ToString()))
            {
                _currentCard = _cards[cardNumber.ToString()];
                return "Card accepted. Please enter your PIN.";
            }
            return "Card not recognized. Please try again.";
        }

        public string AuthenticatePin(string pin) { 
            if(_currentCard == null)
            {
                return "No card inserted.";
            }
            var isValid = _currentCard.ValidatePin(pin);
            if(isValid)
            {
                _pinAttempts = 0;
                return "PIN accepted. You can now perform transactions.";
            }
            else
            {
                _pinAttempts++;
                if (_pinAttempts >= 3)
                {
                    _currentCard = null;
                    _pinAttempts = 0;
                    return "Too many incorrect attempts. Card has been retained.";
                }
                return $"Incorrect PIN. You have {3 - _pinAttempts} attempts left.";
            }

        }

        public string Withdraw(double amount)
        {
            if (_currentCard == null)
            {
                return "No card authenticated.";
            }
            var transaction = new WithdrawTransaction(amount);

            transaction.Execute(_currentCard.LinkedAccount);
            return $"Withdrawal successful. New balance: {_currentCard.LinkedAccount.Balance:C}";
        }

        public string Deposit(double amount)
        {
            if (_currentCard == null)
            {
                return "No card authenticated.";
            }
            var transaction = new DepositTransaction(amount);
            transaction.Execute(_currentCard.LinkedAccount);
            return $"Deposit successful. New balance: {_currentCard.LinkedAccount.Balance:C}";
        }

        public string CheckBalance()
        {
            if (_currentCard == null)
            {
                return "No card authenticated.";
            }
            return $"Current balance: {_currentCard.LinkedAccount.Balance:C}";
        }

    }
}
