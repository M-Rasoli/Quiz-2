using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage.Json;
using Quiz_2.Contracts.RepositoryContracts;
using Quiz_2.Contracts.ServiceContracts;

namespace Quiz_2.Services
{
    public class TempCodeService(ITempCodeRepository _tempCodeRepository) : ITempCodeService
    {
        public bool CheckTempCode(string code)
        {
            string tempCode = _tempCodeRepository.ReadAllData();
            if(tempCode == code)
                return true;
            throw new Exception("Wrong Temporary Code");
        }

        public void GenerateCode()
        {
            Random generator = new Random();
            string code = generator.Next(0, 1000000).ToString("D6");

            _tempCodeRepository.WriteAllData(code);
        }

        public string GetTemporaryCode()
        {
            return _tempCodeRepository.ReadAllData();
        }
    }
}
