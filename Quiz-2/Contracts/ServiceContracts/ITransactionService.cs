using Quiz_2.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quiz_2.Entities;

namespace Quiz_2.Contracts.ServiceContracts
{
    public interface ITransactionService
    {
        List<GetTransactionDto> GetTransactionByCardNumber(string cardNumber);
        List<GetTransactionDto> GetTransactionForDestination(string cardNumber);
        int AddNewTransaction(string sourceCardNumber,string destinationCardNumber,float Amount);
        float CheckCardBalance(string cardNumber, float Amount);
        void CheckDestinationCard(string cardNumberDestination, string source);
        void CheckDailyLimmit(string cardNumber, float amount);
        float CalculateFee(float amount);
    }
}
