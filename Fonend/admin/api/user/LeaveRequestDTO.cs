using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fonend.admin.api.user
{
    public class LeaveRequestDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; } // Tên nhân viên
        public string LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; } // "Approved", "Rejected", "Pending"
    }
}
