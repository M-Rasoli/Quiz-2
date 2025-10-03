using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz_2.Contracts.ServiceContracts
{
    public interface IAuthenticationService
    {
        string Login(string cardNumber, string password);
        bool CheckCardBloced(string cardNumber);
    }
}
