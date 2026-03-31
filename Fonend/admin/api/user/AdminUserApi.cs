using Fonend.api.jwt;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Fonend.admin.api.user
{
    public class AdminUserApi
    {
        private readonly HttpClient _http = ApiClient.Instance;
        private const string BaseUrl = "api/admin/users";

        // 1. Lấy tất cả User (Trong danh sách trả về sẽ có cả Id thật và FakeId)
        public async Task<List<UserFullDTO>> GetAllUsersAsync()
        {
            return await _http.GetFromJsonAsync<List<UserFullDTO>>($"{BaseUrl}/all");
        }

        // 2. Lấy chi tiết 1 User (SỬA: int -> string id để truyền FakeId)
        public async Task<UserFullDTO> GetUserByIdAsync(string id)
        {
            return await _http.GetFromJsonAsync<UserFullDTO>($"{BaseUrl}/{id}");
        }

        // 3. Khóa/Mở khóa User (SỬA: int -> string id để truyền FakeId)
        public async Task<bool> ToggleUserStatusAsync(string id, bool isLock)
        {
            var response = await _http.PutAsJsonAsync($"{BaseUrl}/{id}/status", new { IsLock = isLock });
            return response.IsSuccessStatusCode;
        }

        // 4. Xem điểm danh theo tháng (SỬA: int -> string id để truyền FakeId)
        public async Task<List<dynamic>> GetAttendanceAsync(string id, int month, int year)
        {
            return await _http.GetFromJsonAsync<List<dynamic>>($"{BaseUrl}/{id}/attendance/{month}/{year}");
        }

        // 5. Xem đơn xin nghỉ của 1 User cụ thể (SỬA: int -> string id để truyền FakeId)
        public async Task<List<dynamic>> GetUserLeavesAsync(string id)
        {
            return await _http.GetFromJsonAsync<List<dynamic>>($"{BaseUrl}/{id}/leaves");
        }

        // 6. Duyệt/Từ chối đơn nghỉ (GIỮ NGUYÊN: leaveId là int vì Backend xử lý ID đơn nghỉ trực tiếp)
        public async Task<bool> ReviewLeaveAsync(int leaveId, string status)
        {
            var response = await _http.PutAsJsonAsync($"{BaseUrl}/leave/{leaveId}/review", new { Status = status });
            return response.IsSuccessStatusCode;
        }

        // 7. Lấy Dashboard tổng quát ngày hôm nay (Không dùng ID)
        public async Task<DailyDashboardDTO> GetDailyDashboardAsync(DateTime? date = null)
        {
            string dateStr = (date ?? DateTime.Now).ToString("yyyy-MM-dd");
            string url = $"{BaseUrl}/daily-dashboard?date={dateStr}";
            return await _http.GetFromJsonAsync<DailyDashboardDTO>(url);
        }

        // 8. Lấy thống kê tổng hợp theo tháng (SỬA: int -> string id để truyền FakeId)
        public async Task<UserMonthlySummaryDTO> GetMonthlySummaryAsync(string id, int month, int year)
        {
            string url = $"{BaseUrl}/{id}/monthly-summary/{month}/{year}";
            return await _http.GetFromJsonAsync<UserMonthlySummaryDTO>(url);
        }

        // 9. Lấy toàn bộ đơn xin nghỉ của cả công ty (Cho màn hình Quản lý đơn nghỉ)
        public async Task<List<LeaveRequestDTO>> GetAllLeavesAsync()
        {
            return await _http.GetFromJsonAsync<List<LeaveRequestDTO>>($"{BaseUrl}/leaves/all");
        }
    }
}