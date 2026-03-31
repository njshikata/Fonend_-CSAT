using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fonend.api.info
{
    public class UserProfileResponse
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string CitizenId { get; set; }
        public string Dob { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string Position { get; set; }
        public string DepartmentName { get; set; }
        public string RoleName { get; set; }
        public string JoinDate { get; set; }
        public string BankAccount { get; set; }
        public string BankName { get; set; }
        public string TaxId { get; set; }
    }
}
