using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quiz_2.Contracts.RepositoryContracts;
using Quiz_2.Contracts.ServiceContracts;

namespace Quiz_2.Services
{
    public class AuthenticationService(ICardRepository _cardRepository) : IAuthenticationService
    {
        public string Login(string cardNumber, string password)
        {
            var card = _cardRepository.GetCardByCardNumber(cardNumber);
            if (card != null)
            {
                if (!CheckCardBloced(cardNumber))
                {
                    throw new Exception("Your Card Has Been Blocked");
                }
                if (card.Password == password)
                {
                    if (card.IsActive == false)
                    {
                        throw new Exception("Your Card Has Been Blocked.");
                    }
                    Session.LoggedInCard = card;
                    return card.CardNumber;
                }
                else
                {
                    var wrong = _cardRepository.UpdateCardWorngPassword(cardNumber);
                    throw new Exception($"Wrong Password {wrong} times!");
                }
                    
            }
            throw new Exception("Username Or Password is Wrong");
        }

        public bool CheckCardBloced(string cardNumber)
        {
            var card = _cardRepository.GetCardByCardNumber(cardNumber);
            if (card.IsActive == false)
            {
                return false;
            }
            if (card.WorngPassword == 3)
            {
                _cardRepository.UpdateCardIsActive(cardNumber);
                return false;
            }

            return true;
        }
    }
}
