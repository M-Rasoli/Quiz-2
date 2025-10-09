using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz_2.Contracts.ServiceContracts
{
    public interface ITempCodeService
    {
        bool CheckTempCode(string code);
        void GenerateCode();
        string GetTemporaryCode();
    }
}
