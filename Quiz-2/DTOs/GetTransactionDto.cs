using Quiz_2.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz_2.DTOs
{
    public class GetTransactionDto
    {
        public string SourceCardNumber { get; set; }
        public string DestinationCardNumber { get; set; }
        public float Amount { get; set; }
        public string TransactionDate { get; set; } 
        public bool IsSuccessful { get; set; }
    }
}
