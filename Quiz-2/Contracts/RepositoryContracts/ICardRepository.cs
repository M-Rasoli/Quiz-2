using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quiz_2.Entities;

namespace Quiz_2.Contracts.RepositoryContracts
{
    public interface ICardRepository
    {
        //CRUD
        string UpdateCardBalanceDecreases(string cardNumber, float balance);
        void UpdateCardBalanceIncrease(string cardNumber, float balance);
        void UpdateCardIsActive(string cardNumber);
        int UpdateCardWorngPassword(string cardNumber);
        float GetCardBalance(string cardNumber);
        Card GetCardByCardNumber(string cardNumber);
    }
}
