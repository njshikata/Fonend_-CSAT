using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Fonend.api.jwt
{
    public class AuthInterceptor : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (TokenStorage.HasToken)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", TokenStorage.CurrentToken);
            }

            var response = await base.SendAsync(request, cancellationToken);

            // MỚI: Nếu Server bảo Token sai hoặc hết hạn (401)
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                TokenStorage.Clear();
                // Có thể phát một Event ở đây để Form Login tự hiện lên
            }

            return response;
        }
    }
}
