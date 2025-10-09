using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz_2.Contracts.RepositoryContracts
{
    public interface ITempCodeRepository
    {
        string ReadAllData();
        void WriteAllData(string code);
    }
}
