using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fonend.api.Leave
{
    // Dùng để gửi đơn lên
    public class LeaveSubmitRequest
    {
        public string LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; }
    }

    // Dùng để nhận lịch sử nghỉ phép về
    public class LeaveHistoryResponse
    {
        public string FakeId { get; set; } // ID đã mã hóa Caesar
        public string LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public string Reason { get; set; }
    }
}
