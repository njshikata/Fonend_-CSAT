using Fonend.api.jwt;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fonend.api.info
{
    public class ProfileAPI
    {
        public async Task<UserProfileResponse> GetMyProfileAsync()
        {
            try
            {
                // Gọi GET: api/user/profile
                // Interceptor sẽ tự động thêm Header: Bearer <Token>
                var response = await ApiClient.Instance.GetAsync("api/user/profile");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<UserProfileResponse>(json);
                }
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
