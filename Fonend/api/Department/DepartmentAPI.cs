using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json; // Cài NuGet Newtonsoft.Json nhé Khải
using Fonend.api.jwt;

namespace Fonend.api.Department
{
    internal class DepartmentAPI
    {
        // Hàm lấy danh sách phòng ban
        public static async Task<List<DepartmentNameDTO>> GetDepartmentNamesAsync()
        {
            try
            {
                // Dùng cái Instance xịn có sẵn Interceptor của ông
                var response = await ApiClient.Instance.GetAsync("api/departments/names");

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();

                    // Ép kiểu từ Json về List DTO
                    return JsonConvert.DeserializeObject<List<DepartmentNameDTO>>(json);
                }

                return new List<DepartmentNameDTO>();
            }
            catch (Exception ex)
            {
                // Có lỗi thì log ra hoặc quăng lỗi lên Form xử lý
                Console.WriteLine("Lỗi API Department: " + ex.Message);
                return new List<DepartmentNameDTO>();
            }
        }
    }
}