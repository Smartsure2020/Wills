namespace WillApp.Server.Security;

public sealed class RecoveryKeycloakBackchannelHandler : DelegatingHandler
{
    private readonly Uri _publicBase;
    private readonly Uri _internalBase;

    public RecoveryKeycloakBackchannelHandler(string publicBase, string internalBase)
        : base(new HttpClientHandler())
    {
        _publicBase = new Uri(publicBase.TrimEnd('/') + "/");
        _internalBase = new Uri(internalBase.TrimEnd('/') + "/");
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.RequestUri is not null && _publicBase.IsBaseOf(request.RequestUri))
        {
            var relative = _publicBase.MakeRelativeUri(request.RequestUri);
            request.RequestUri = new Uri(_internalBase, relative);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
