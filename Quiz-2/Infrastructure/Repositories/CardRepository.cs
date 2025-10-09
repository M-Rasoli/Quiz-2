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
        public string? GetHolderCardName(string cardNumber)
        {
            return _context.Cards.AsNoTracking()
                .Where(c => c.CardNumber == cardNumber)
                .Select(c => c.HolderName)
                .FirstOrDefault();
        }
        public void UpdateCardBalance(string cardNumber, float balance)
        {
            _context.Cards
                .Where(x => x.CardNumber == cardNumber)
                .ExecuteUpdate(setters => setters
                    .SetProperty(x => x.Balance, x => x.Balance + balance));

        }
        public float GetCardBalance(string cardNumber)
        {
            return _context.Cards
                .AsNoTracking()
                .Where(c => c.CardNumber == cardNumber)
                .Select(c => c.Balance)
                .FirstOrDefault();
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
            //_context.Cards
            //    .Where(c => c.CardNumber == cardNumber)
            //    .ExecuteUpdate(set => set
            //        .SetProperty(c => c.WorngPassword, c => c.WorngPassword + 1));
        }

        public Card? GetCardByCardNumber(string cardNumber)
        {
            return _context.Cards.AsNoTracking().FirstOrDefault(x => x.CardNumber == cardNumber);
        }

        public string UpdateCardPassword(string cardNumber ,string password)
        {
            _context.Cards
                .Where(c => c.CardNumber == cardNumber)
                .ExecuteUpdate(setter => setter
                    .SetProperty(c => c.Password, password));
            return cardNumber;
        }

        public bool CheckOldPassword(string cardNumber, string oldPassword)
        {
            return _context.Cards.Any(c => c.CardNumber == cardNumber && c.Password == oldPassword);
        }

        public void UpdateDailyLimit(string cardNumber, float amount)
        {
            _context.Cards
                .Where(c => c.CardNumber == cardNumber)
                .ExecuteUpdate(set => set
                    .SetProperty(c => c.DailyLimmit,c => c.DailyLimmit + amount));
        }
    }
}
