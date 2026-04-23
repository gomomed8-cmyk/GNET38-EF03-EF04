using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment4.Models
{
    internal class Branch
    {
        [Key]
        public int Code {  get; set; }
        public string Name { get; set; } = "";
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public int ManagerId { get; set; }
        public Manager Manager { get; set; }

        public ICollection<Account> Account { get; set; }  =new HashSet<Account>();

    }
}
