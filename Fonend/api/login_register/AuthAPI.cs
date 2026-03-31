using Fonend.api.login_register.login;
using Fonend.api.login_register.register;
using Fonend.api.login_register.handshake; // Namespace mới cho Handshake
using Fonend.api.mahoa;                   // Namespace chứa DiffieHellmanCustom
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace Fonend.api.jwt
{
    public class AuthAPI
    {
        private readonly DiffieHellmanCustom _dh = new DiffieHellmanCustom();

        /// <summary>
        /// BƯỚC 1: Thực hiện bắt tay (Handshake) để thiết lập Shared Secret
        /// </summary>
        public async Task<bool> HandshakeAsync()
        {
            try
            {
                // A. Tạo cặp khóa bí mật và công khai tại máy Client
                BigInteger clientPrivKey = _dh.CreatePrivateKey();
                BigInteger clientPubKey = _dh.CreatePublicKey(clientPrivKey);

                // B. Gửi Public Key của Client lên Server
                var handshakeData = new HandshakeRequest { ClientPublicKey = clientPubKey.ToString() };
                var json = JsonConvert.SerializeObject(handshakeData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await ApiClient.Instance.PostAsync("api/auth/handshake", content);
                if (!response.IsSuccessStatusCode) return false;

                var responseString = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<HandshakeResponse>(responseString);

                if (result != null && !string.IsNullOrEmpty(result.ServerPublicKey))
                {
                    // C. Nhận Public Key của Server và tính toán Shared Secret ngay tại Client
                    BigInteger serverPubKey = BigInteger.Parse(result.ServerPublicKey);
                    BigInteger sharedSecret = _dh.DeriveSharedSecret(serverPubKey, clientPrivKey);

                    // D. Lưu Shared Secret vào bộ nhớ tạm để dùng mã hóa dữ liệu cho các bước sau
                    // Lưu ý: SharedSecret này không bao giờ được gửi qua mạng nữa
                    TokenStorage.SaveSharedSecret(sharedSecret.ToString());

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi Handshake: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// BƯỚC 2: Đăng nhập (Chỉ gọi sau khi đã Handshake thành công)
        /// </summary>
        public async Task<LoginResponse> LoginAsync(string email, string password)
        {
            try
            {
                var loginData = new LoginRequest
                {
                    Email = email,
                    Password = password // Trong thực tế sẽ dùng SharedSecret để mã hóa password ở đây
                };

                var json = JsonConvert.SerializeObject(loginData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await ApiClient.Instance.PostAsync("api/auth/login", content);
                var responseString = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<LoginResponse>(responseString);

                if (result != null && result.Success)
                {
                    TokenStorage.Save(result.Token);
                }

                return result;
            }
            catch (Exception ex)
            {
                return new LoginResponse { Success = false, Message = "Lỗi kết nối máy chủ: " + ex.Message };
            }
        }

        /// <summary>
        /// BƯỚC 3: Đăng ký thành viên
        /// </summary>
        public async Task<RegisterResponse> RegisterAsync(RegisterRequest regData)
        {
            try
            {
                var json = JsonConvert.SerializeObject(regData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await ApiClient.Instance.PostAsync("api/auth/register", content);
                var responseString = await response.Content.ReadAsStringAsync();

                return JsonConvert.DeserializeObject<RegisterResponse>(responseString);
            }
            catch (Exception ex)
            {
                return new RegisterResponse { Success = false, Message = "Lỗi kết nối: " + ex.Message };
            }
        }

        public void Logout()
        {
            TokenStorage.Clear();
            TokenStorage.ClearSharedSecret(); // Xóa cả khóa bí mật chung khi đăng xuất
        }
    }
}