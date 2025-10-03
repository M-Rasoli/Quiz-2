using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz_2.Entities
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public string SourceCardNumber { get; set; }
        public Card SourceCard { get; set; }
        public string DestinationCardNumber { get; set; }
        public Card DestinationCard { get; set; }
        public float Amount { get; set; }
        public string TransactionDate { get; set; } = DateTime.Now.ToString();
        public bool IsSuccessful { get; set; }

    }
}
