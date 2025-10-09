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
            var sourceBalance = CheckCardBalance(sourceCardNumber, Amount);
            CheckDestinationCard(destinationCardNumber, sourceCardNumber);
            CheckDailyLimmit(sourceCardNumber, Amount);
            Transaction newTransaction = new Transaction();
            newTransaction.SourceCardNumber = sourceCardNumber;
            newTransaction.DestinationCardNumber = destinationCardNumber;
            if (Amount <= 0)
            {
                throw new Exception("Invalid Amount");
            }
            newTransaction.Amount = Amount;
            newTransaction.IsSuccessful = true;
            _cardRepository.UpdateCardBalance(sourceCardNumber, -sourceBalance);
            //Set Rollback logic here !
            _cardRepository.UpdateCardBalance(destinationCardNumber, +Amount);
            return _transactionRepository.AddNewTransaction(newTransaction);

        }

        public float CheckCardBalance(string cardNumber, float Amount)
        {
            var fee = CalculateFee(Amount);
            var total = fee + Amount;
            var balance = _cardRepository.GetCardBalance(cardNumber);
            if ((balance - total) < 0)
            {
                throw new Exception("Not enough balance");
            }
            return total;
        }
        public float CalculateFee(float amount)
        {
            if (amount > 1000)
                return amount * 0.15f;

            else return amount * 0.05f;

        }
        public void CheckDestinationCard(string cardNumberDestination, string source)
        {
            var destiCard = _cardRepository.GetCardByCardNumber(cardNumberDestination);
            if (cardNumberDestination.Length != 16 
                || destiCard == null 
                || cardNumberDestination == source 
                || destiCard.IsActive == false)
                throw new Exception("Invalid Destination Card");

            if (destiCard.IsActive == false)
                throw new Exception("Destination Card is not active");
            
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
            float limmit = 15000;
            var card = _cardRepository.GetCardByCardNumber(cardNumber);
            var day = _transactionRepository.GetLastTransactionForCard(cardNumber);
            var now = DateTime.Now.Day;

            if (day == now && (card.DailyLimmit + amount) >= limmit)
            {
                throw new Exception("You have exceeded your daily limit.");
            }
            else
            {
                _cardRepository.UpdateDailyLimit(cardNumber, amount);
            }

        }


    }
}
