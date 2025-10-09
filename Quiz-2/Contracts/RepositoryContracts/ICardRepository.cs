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
        void UpdateCardBalance(string cardNumber, float balance);
        void UpdateCardIsActive(string cardNumber);
        int UpdateCardWorngPassword(string cardNumber);
        float GetCardBalance(string cardNumber);
        Card? GetCardByCardNumber(string cardNumber);
        string UpdateCardPassword(string cardNumber, string password);
        bool CheckOldPassword(string cardNumber, string oldPassword);
        string? GetHolderCardName(string cardNumber);
        void UpdateDailyLimit(string cardNumber, float amount);
    }
}
