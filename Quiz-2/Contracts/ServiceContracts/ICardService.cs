using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz_2.Contracts.ServiceContracts
{
    public interface ICardService
    {
        string ChangePassword(string cardNumber ,string oldPassword, string newPassword);
        string? GetCardHolderName(string cardNumber);
    }
}
