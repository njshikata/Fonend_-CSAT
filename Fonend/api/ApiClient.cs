using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Fonend.api.jwt
{
    public static class ApiClient
    {
        private static HttpClient _client;

        public static HttpClient Instance
        {
            get
            {
                if (_client == null)
                {
                    // Gắn Interceptor vào HttpClient
                    var handler = new AuthInterceptor { InnerHandler = new HttpClientHandler() };
                    _client = new HttpClient(handler)
                    {
                        BaseAddress = new Uri("http://localhost:8080/")
                    };
                }
                return _client;
            }
        }
    }
}
