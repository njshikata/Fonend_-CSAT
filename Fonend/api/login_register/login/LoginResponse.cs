using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fonend.api.login_register.login
{
    // Dữ liệu Server trả về
    public class LoginResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Token { get; set; }
        public string FullName { get; set; }
        public string RoleName { get; set; }
    }
}
