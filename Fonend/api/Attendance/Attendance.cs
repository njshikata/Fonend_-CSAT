using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fonend.api.Attendance
{
    // Hứng dữ liệu danh sách lịch sử
    public class AttendanceResponse
    {
        public string Id { get; set; }        // ID đã ngụy trang (FakeId)
        public string Date { get; set; }
        public string CheckIn { get; set; }
        public string CheckOut { get; set; }
        public string Status { get; set; }
        public string CheckOutLog { get; set; }
    }

    // Hứng kết quả khi bấm nút Check-in/out
    public class ActionActionResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string RecordedTime { get; set; }
    }

    // Hứng dữ liệu thống kê tháng
    public class MonthlyStatsResult
    {
        public Summary Summary { get; set; }
        public List<string> AbsentDetails { get; set; }
        public List<AttendanceDetail> AttendanceDetails { get; set; }
    }

    public class Summary
    {
        public int TotalStandardDays { get; set; }
        public int ActualWorkDays { get; set; }
        public int LateDays { get; set; }
        public int OvertimeDays { get; set; }
        public int AbsentDays { get; set; }
        public double TotalWorkHours { get; set; } // Tổng giờ làm chính quy (8h/ngày)
        public double TotalOTHours { get; set; }   // Tổng giờ tăng ca
    }

    public class AttendanceDetail
    {
        // Đổi từ DateTime sang string ở đây
        public string Date { get; set; }
        public string CheckIn { get; set; }
        public string CheckOut { get; set; }
        public string Status { get; set; }
        public double WorkHours { get; set; }
        public double OTHours { get; set; }
    }
}
