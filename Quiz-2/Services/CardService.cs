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
        public int UpdateCardBalance(string cardNumber)
        {
            throw new NotImplementedException();
        }

    }
}
