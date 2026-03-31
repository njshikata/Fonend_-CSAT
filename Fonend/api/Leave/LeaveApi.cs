using Fonend.api.Attendance; // Để dùng chung ActionActionResult
using Fonend.api.jwt;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http.Json;

namespace Fonend.api.Leave
{
    public class LeaveApi
    {
        // 1. Gửi đơn xin nghỉ
        public async Task<ActionActionResult> SubmitLeaveAsync(LeaveSubmitRequest req)
        {
            // Backend trả về Ok(new { Message = "..." }) nên ta cần hứng đúng
            var response = await ApiClient.Instance.PostAsJsonAsync("api/leave/submit", req);

            if (response.IsSuccessStatusCode)
            {
                // Nếu backend trả về object ẩn danh, ta có thể tự map hoặc sửa backend trả về ActionActionResult
                return new ActionActionResult { IsSuccess = true, Message = "Gửi đơn thành công!" };
            }
            return new ActionActionResult { IsSuccess = false, Message = "Lỗi gửi đơn!" };
        }

        // 2. Lấy lịch sử nghỉ phép cá nhân
        public async Task<List<LeaveHistoryResponse>> GetMyLeaveHistoryAsync()
        {
            return await ApiClient.Instance.GetFromJsonAsync<List<LeaveHistoryResponse>>("api/leave/my-history");
        }
    }
}