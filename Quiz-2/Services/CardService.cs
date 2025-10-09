using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quiz_2.Contracts.RepositoryContracts;
using Quiz_2.Contracts.ServiceContracts;

namespace Quiz_2.Services
{
    public class CardService(ICardRepository _cardRepository) : ICardService
    {
        public string ChangePassword(string cardNumber, string oldPassword, string newPassword)
        {
            if (_cardRepository.CheckOldPassword(cardNumber, oldPassword))
            {
                _cardRepository.UpdateCardPassword(cardNumber, newPassword);
                return cardNumber;
            }
            else
                throw new Exception("Wrong Password");

        }

        public string? GetCardHolderName(string cardNumber)
        {
            return _cardRepository.GetHolderCardName(cardNumber);
        }

    }
}
