using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace EFCoreAssignment4.Models
{
    internal class Transaction
    {
        [Key]
        public int TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }

        public decimal Amount { get; set; }
        public string TransactionType { get; set; }
        public string Note { get; set; }
        public int AccountNumber { get; set; }
        public Account Account { get; set; }

    }
}
