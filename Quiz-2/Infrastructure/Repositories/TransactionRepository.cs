using Microsoft.EntityFrameworkCore;
using Quiz_2.Contracts.RepositoryContracts;
using Quiz_2.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quiz_2.Infrastructure;
using Quiz_2.Entities;

namespace Quiz_2.Infrastructure.Repositories
{
    public class TransactionRepository(AppDbContext _context) : ITransactionRepository
    {
        public int AddNewTransaction(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
            try
            {
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);                 // پیام کلی
                Console.WriteLine(ex.InnerException?.Message); // پیام دقیق‌تر
            }
            return transaction.TransactionId;
        }

        public List<GetTransactionDto> GetTransactionByCardNumber(string cardNumber)
        {
            return _context.Transactions.AsNoTracking()
                .Where(x => x.SourceCardNumber == cardNumber)
                .Select(x => new GetTransactionDto()
                {
                    SourceCardNumber = x.SourceCardNumber,
                    DestinationCardNumber = x.DestinationCardNumber,
                    Amount = x.Amount,
                    TransactionDate = x.TransactionDate,
                    IsSuccessful = x.IsSuccessful
                    
                }).ToList();
        }
        public List<GetTransactionDto> GetTransactionForDestination(string cardNumber)
        {
            return _context.Transactions.AsNoTracking()
                .Where(x => x.DestinationCardNumber == cardNumber)
                .Select(x => new GetTransactionDto()
                {
                    SourceCardNumber = x.SourceCardNumber,
                    DestinationCardNumber = x.DestinationCardNumber,
                    Amount = x.Amount,
                    TransactionDate = x.TransactionDate,
                    IsSuccessful = x.IsSuccessful

                }).ToList();
        }

        public int GetLastTransactionForCard(string cardNumber)
        {
            DateTime date = DateTime.Now;
            var lastTransactionId = _context.Transactions
                .OrderByDescending(t => t.TransactionId)
                .Select(t => t.TransactionId)
                .FirstOrDefault();
            var card = _context.Transactions
                .FirstOrDefault(x => x.SourceCardNumber == cardNumber && x.TransactionId == lastTransactionId);
            if (card != null)
            {
                date = DateTime.Parse(card.TransactionDate);
            }
            else
            {
                date = DateTime.Now;
            }
                var lastDay = date.Day;
            return lastDay;
        }

    }
}
