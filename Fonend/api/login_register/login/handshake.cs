using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fonend.api.login_register.handshake
{
    public class HandshakeRequest
    {
        public string ClientPublicKey { get; set; }
    }

    public class HandshakeResponse
    {
        public string ServerPublicKey { get; set; }
        public string SharedSecret { get; set; } // Dùng để demo/kiểm tra sự trùng khớp
        public string Message { get; set; }
    }
}
