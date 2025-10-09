using Microsoft.EntityFrameworkCore.Metadata;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quiz_2.Contracts.RepositoryContracts;

namespace Quiz_2.Infrastructure.TextFileRepository
{
    public class TempCodeRepository : ITempCodeRepository
    {
        private readonly string path = @"C:\Users\SinaSoft\Desktop\Quiz 2\Quiz-2\TemporaryPassword.txt";

        public void WriteAllData(string code)
        {
            File.WriteAllText(path, code);
        }
        public string ReadAllData()
        {
            var text = File.ReadAllText(path);
            return text;
        }

    }
}
