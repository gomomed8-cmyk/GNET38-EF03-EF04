using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment4.Models
{
    internal class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Address { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Email {  get; set; }
        public string PhoneNumber { get; set; }

        public string Nationaild { get; set; }

        public string CustomerType { get; set; }

       

        public ICollection<Account> Account { get; set; }=new HashSet<Account>();
    }
}
