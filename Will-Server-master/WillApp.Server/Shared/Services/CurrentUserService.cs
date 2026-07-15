using System.Security.Claims;

namespace WillApp.Server.Shared.Services;

public sealed class CurrentUserService : ICurrentUserService
{
    private const string NameIdentifierClaim = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier";
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? AccountId => _httpContextAccessor.HttpContext?.User?.FindFirstValue(NameIdentifierClaim)
        ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("sub");
}
