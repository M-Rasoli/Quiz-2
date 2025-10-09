using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quiz_2.DTOs;
using Quiz_2.Entities;

namespace Quiz_2.Contracts.RepositoryContracts
{
    public interface ITransactionRepository
    {
        List<GetTransactionDto> GetTransactionByCardNumber(string cardNumber);
        List<GetTransactionDto> GetTransactionForDestination(string cardNumber);
        int AddNewTransaction(Transaction transaction);
        int GetLastTransactionForCard(string cardNumber);
       

    }
}
