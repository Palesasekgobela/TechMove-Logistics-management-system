using System.Net.Http.Headers;

namespace GLMS.Services
{
    public class AuthHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (!string.IsNullOrEmpty(TokenService.Token))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", TokenService.Token);
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}