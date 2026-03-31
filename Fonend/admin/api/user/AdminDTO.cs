using System;
using System.Collections.Generic;

namespace Fonend.admin.api.user
{
    // Hứng thông tin Full của User
    public class UserFullDTO
    {
        public int Id { get; set; }
        public string FakeId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string CitizenId { get; set; }
        public DateTime Dob { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string BankAccount { get; set; }
        public string BankName { get; set; }
        public string TaxId { get; set; }
        public string DepartmentName { get; set; }
        public string RoleName { get; set; }
        public string Position { get; set; }
        public DateTime JoinDate { get; set; }
        public int Status { get; set; }
    }

    // Hứng dữ liệu Dashboard
    public class DailyDashboardDTO
    {
        public string Date { get; set; }
        public DashboardSummary Summary { get; set; }
        public DashboardDetails Details { get; set; }
    }

    public class DashboardSummary
    {
        public int TotalStaff { get; set; }
        public int Present { get; set; }
        public int OnTime { get; set; }
        public int Late { get; set; }
        public int OnLeave { get; set; }
        public int Absent { get; set; }
    }

    public class DashboardDetails
    {
        public List<PresentDetail> PresentDetails { get; set; } // MỚI: Danh sách toàn bộ người đi làm
        public List<LateDetail> LateDetails { get; set; }
        public List<LeaveDetail> LeaveDetails { get; set; }
        public List<AbsentDetail> AbsentDetails { get; set; }
    }

    public class LateDetail
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string CheckIn { get; set; }
    }
    public class UserMonthlySummaryDTO
    {
        public int UserId { get; set; }
        public MonthlyStats Stats { get; set; }
    }

    public class MonthlyStats
    {
        public int TotalWorkingDays { get; set; }
        public int OnTimeDays { get; set; }
        public int LateDays { get; set; }
        public int LeaveDays { get; set; } // Phép mấy ngày
        public double OvertimeHours { get; set; }
    }
    

    public class PresentDetail
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string CheckIn { get; set; }
        public string Status { get; set; }
    }

    // Thêm UserId vào đây để Grid so khớp ID cho chuẩn
    public class LeaveDetail
    {
        public int UserId { get; set; } // <--- Thêm dòng này
        public string FullName { get; set; }
        public string Type { get; set; }
    }
    public class AttendanceRecordDTO
    {
        public DateTime Date { get; set; }
        public TimeSpan? CheckIn { get; set; }
        public TimeSpan? CheckOut { get; set; }
        public string Status { get; set; }
        public string CheckOutLog { get; set; }
    }
    public class AbsentDetail { public int Id { get; set; } public string FullName { get; set; } public string Department { get; set; } }
}