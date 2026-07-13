using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using System.Net.Http.Headers;

namespace WillApp.Client.Core.Middleware;

public sealed class OIDCTokenHandler : DelegatingHandler
{
    private readonly IAccessTokenProvider _accessTokenProvider;

    public OIDCTokenHandler(IAccessTokenProvider accessTokenProvider)
    {
        _accessTokenProvider = accessTokenProvider;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            // Get the access token
            AccessTokenResult accessTokenResult = await _accessTokenProvider.RequestAccessToken();

            var didGetToken = accessTokenResult.TryGetToken(out var accessToken);

            if (!string.IsNullOrEmpty(accessToken.Value))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken.Value);
            }
        }
        catch (Exception ex)
        {

        }

        return await base.SendAsync(request, cancellationToken);
    }
}
