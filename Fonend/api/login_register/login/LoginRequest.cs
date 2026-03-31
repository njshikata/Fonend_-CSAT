using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fonend.api.login_register.login
{
    // Dữ liệu gửi đi
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
