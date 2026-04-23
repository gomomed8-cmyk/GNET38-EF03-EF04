using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace EFCoreAssignment4.Models
{
    internal class Account
    {
        [Key]
        public int AccountNumber { get; set; }

        public decimal CurrentBalance { get; set; }

        public string AccountType { get; set; }
        public DateTime OpeingDate { get; set; }

        public int BranchCode { get; set; }
        public Branch Branch { get; set; }

        public AccountInfo AccountInfo { get; set; }
        public ICollection<Transaction> Transaction { get; set; }=new HashSet<Transaction>();


        public ICollection<Customer> Customer { get; set; } = new HashSet<Customer>();
    }
}
