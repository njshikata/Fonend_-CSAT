using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Fonend.api.jwt
{
    public static class SessionContext
    {
        public static string GetCurrentRole()
        {
            if (!TokenStorage.HasToken) return null;

            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadToken(TokenStorage.CurrentToken) as JwtSecurityToken;

                // Backend bạn đặt tên claim là ClaimTypes.Role, thường nó map vào "role" hoặc link schema
                return jsonToken?.Claims.FirstOrDefault(c => c.Type == "role" || c.Type.EndsWith("role"))?.Value;
            }
            catch { return null; }
        }

        public static bool IsAdmin => GetCurrentRole()?.ToUpper() == "ADMIN";

        public static string Username
        {
            get
            {
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadToken(TokenStorage.CurrentToken) as JwtSecurityToken;
                return jsonToken?.Claims.FirstOrDefault(c => c.Type == "unique_name" || c.Type == "name")?.Value;
            }
        }
    }
}
