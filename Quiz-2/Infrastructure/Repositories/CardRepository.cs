using Microsoft.EntityFrameworkCore.Storage.Json;
using Quiz_2.Contracts.RepositoryContracts;
using Quiz_2.Entities;
using Quiz_2.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Quiz_2.Infrastructure.Repositories
{
    public class CardRepository(AppDbContext _context) : ICardRepository
    {
        public string UpdateCardBalanceDecreases(string cardNumber, float balance)
        {
            var card = _context.Cards.FirstOrDefault(x => x.CardNumber == cardNumber);
            card.Balance = card.Balance - balance;
            _context.SaveChanges();
            return card.CardNumber;

        }

        public void UpdateCardBalanceIncrease(string cardNumber, float balance)
        {
            var card = _context.Cards.FirstOrDefault(x => x.CardNumber == cardNumber);
            card.Balance = card.Balance + balance;
            _context.SaveChanges();
        }

        public float GetCardBalance(string cardNumber)
        {
            var card = _context.Cards.FirstOrDefault(x => x.CardNumber == cardNumber);
            return card.Balance;
        }

        public void UpdateCardIsActive(string cardNumber)
        {
            var card = _context.Cards.FirstOrDefault(x => x.CardNumber == cardNumber);
            card.IsActive = false;
            _context.SaveChanges();
            
        }

        public int UpdateCardWorngPassword(string cardNumber)
        {
            var card = _context.Cards.FirstOrDefault(x => x.CardNumber == cardNumber);
            card.WorngPassword = card.WorngPassword + 1;
            _context.SaveChanges();
            return card.WorngPassword;
        }

        public Card GetCardByCardNumber(string cardNumber)
        {
            return _context.Cards.FirstOrDefault(x => x.CardNumber == cardNumber);
        }
    }
}
