using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fonend.api.jwt
{
    public static class TokenStorage
    {
        // 1. Lưu trữ JWT Token (Dùng cho các API cần xác thực)
        public static string CurrentToken { get; set; }

        // 2. Lưu trữ Shared Secret (Dùng làm khóa mã hóa TripleDES/AES sau này)
        public static string CurrentSharedSecret { get; set; }

        // Các phương thức cho JWT Token
        public static void Save(string token) => CurrentToken = token;
        public static void Clear() => CurrentToken = null;
        public static bool HasToken => !string.IsNullOrEmpty(CurrentToken);

        // --- BỔ SUNG CÁC PHƯƠNG THỨC CHO SHARED SECRET ---

        /// <summary>
        /// Lưu khóa bí mật chung thu được sau khi Handshake
        /// </summary>
        public static void SaveSharedSecret(string secret) => CurrentSharedSecret = secret;

        /// <summary>
        /// Xóa khóa bí mật chung khi đăng xuất hoặc lỗi
        /// </summary>
        public static void ClearSharedSecret() => CurrentSharedSecret = null;

        /// <summary>
        /// Kiểm tra xem đã có khóa bí mật chung chưa
        /// </summary>
        public static bool HasSharedSecret => !string.IsNullOrEmpty(CurrentSharedSecret);
    }
}