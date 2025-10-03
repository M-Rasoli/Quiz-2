using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quiz_2.Contracts.RepositoryContracts;
using Quiz_2.Contracts.ServiceContracts;
using Quiz_2.DTOs;
using Quiz_2.Entities;

namespace Quiz_2.Services
{
    public class TransactionService(ITransactionRepository _transactionRepository, ICardRepository _cardRepository) : ITransactionService
    {
        public int AddNewTransaction(string sourceCardNumber, string destinationCardNumber, float Amount)
        {
            CheckCardBalance(sourceCardNumber, Amount);
            CheckDestinationCard(destinationCardNumber, sourceCardNumber);
            CheckDailyLimmit(sourceCardNumber,Amount);
            Transaction newTransaction = new Transaction();
            newTransaction.SourceCardNumber = sourceCardNumber;
            if (destinationCardNumber.Length != 16)
            {
                throw new Exception("Invalid Card Number");
            }
            newTransaction.DestinationCardNumber = destinationCardNumber;
            if (Amount <= 0)
            {
                throw new Exception("Invalid Amount");
            }
            newTransaction.Amount = Amount;
            newTransaction.IsSuccessful = true;
            _cardRepository.UpdateCardBalanceDecreases(sourceCardNumber, Amount);
            _cardRepository.UpdateCardBalanceIncrease(destinationCardNumber, Amount);
            return _transactionRepository.AddNewTransaction(newTransaction);

        }

        public void CheckCardBalance(string cardNumber, float Amount)
        {
            var balance = _cardRepository.GetCardBalance(cardNumber);
            if ((balance - Amount) < 0)
            {
                throw new Exception("Not enough balance");
            }
        }

        public void CheckDestinationCard(string cardNumberDestination, string source)
        {
            var destiCard = _cardRepository.GetCardByCardNumber(cardNumberDestination);
            if (destiCard == null)
            {
                throw new Exception("Invalid Destination Card");
            }

            if (cardNumberDestination == source)
            {
                throw new Exception("Invalid Destination Card");
            }

            if (destiCard.IsActive == false)
            {
                throw new Exception("Destination Card is not active");
            }
        }

        public List<GetTransactionDto> GetTransactionByCardNumber(string cardNumber)
        {
            return _transactionRepository.GetTransactionByCardNumber(cardNumber);
        }

        public List<GetTransactionDto> GetTransactionForDestination(string cardNumber)
        {
            return _transactionRepository.GetTransactionForDestination(cardNumber);
        }

        public void CheckDailyLimmit(string cardNumber, float amount)
        {
            float limmit = 250;
            var card = _cardRepository.GetCardByCardNumber(cardNumber);
            var day = _transactionRepository.GetLastTransactionForCard(cardNumber);
            var now = DateTime.Now.Day;

            if (day == now && (card.DailyLimmit + amount) >= limmit)
            {
                throw new Exception("You have exceeded your daily limit.");
            }
            else
            {
                card.DailyLimmit = card.DailyLimmit + amount;
            }

        }
    }
}
