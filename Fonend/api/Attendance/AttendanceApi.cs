using Fonend.api.jwt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Json;
namespace Fonend.api.Attendance
{
    public class AttendanceApi
    {
        // 1. Gửi lệnh Check-in
        public async Task<ActionActionResult> CheckInAsync()
        {
            var response = await ApiClient.Instance.PostAsync("api/attendance/checkin", null);
            return await response.Content.ReadFromJsonAsync<ActionActionResult>();
        }

        // 2. Gửi lệnh Check-out
        public async Task<ActionActionResult> CheckOutAsync(bool confirm = false)
        {
            try
            {
                // Thêm .ConfigureAwait(false) ở cuối các lệnh await trong lớp API
                var response = await ApiClient.Instance.PostAsync($"api/attendance/checkout?confirm={confirm}", null).ConfigureAwait(false);

                if (!response.IsSuccessStatusCode)
                {
                    return new ActionActionResult { IsSuccess = false, Message = "Lỗi Server: " + response.StatusCode };
                }

                return await response.Content.ReadFromJsonAsync<ActionActionResult>().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                return new ActionActionResult { IsSuccess = false, Message = "Lỗi kết nối: " + ex.Message };
            }
        }

        // 3. Lấy lịch sử cá nhân (Có chứa FakeId)
        public async Task<List<AttendanceResponse>> GetMyHistoryAsync()
        {
            return await ApiClient.Instance.GetFromJsonAsync<List<AttendanceResponse>>("api/attendance/my-history");
        }

        // 4. Lấy thống kê theo tháng
        public async Task<MonthlyStatsResult> GetStatsAsync(int month, int year)
        {
            string url = $"api/attendance/stats/{month}/{year}";
            return await ApiClient.Instance.GetFromJsonAsync<MonthlyStatsResult>(url);
        }

        // 5. Xem chi tiết bằng FakeId (Ngụy trang link)
        public async Task<string> GetDetailAsync(string fakeId)
        {
            // API trả về object ẩn danh { Message: "..." }
            var result = await ApiClient.Instance.GetFromJsonAsync<dynamic>($"api/attendance/detail/{fakeId}");
            return result?.Message;
        }
    }
}
