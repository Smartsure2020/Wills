using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

namespace WillApp.Server.RecoveryTests;

public sealed class RecoveryGate4ASecurityTests
{
    private static readonly string RepositoryRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    [Fact]
    public void JwtValidationRejectsWrongIssuerAudienceExpiredUnsignedInvalidSignatureAndOtherRealm()
    {
        using var trustedRsa = RSA.Create(2048);
        using var otherRsa = RSA.Create(2048);

        var trustedKey = new RsaSecurityKey(trustedRsa) { KeyId = "trusted" };
        var otherKey = new RsaSecurityKey(otherRsa) { KeyId = "other" };

        var parameters = CreateValidationParameters("http://localhost:8081/realms/elevate-protector", "elevate-web", trustedKey);

        Assert.True(Validate(CreateToken(parameters.ValidIssuer, "elevate-web", trustedKey, DateTime.UtcNow.AddMinutes(5)), parameters));
        Assert.False(Validate(CreateToken("http://localhost:8081/realms/wrong", "elevate-web", trustedKey, DateTime.UtcNow.AddMinutes(5)), parameters));
        Assert.False(Validate(CreateToken(parameters.ValidIssuer, "wrong-client", trustedKey, DateTime.UtcNow.AddMinutes(5)), parameters));
        Assert.False(Validate(CreateToken(parameters.ValidIssuer, "elevate-web", trustedKey, DateTime.UtcNow.AddMinutes(-1)), parameters));
        Assert.False(Validate(CreateUnsignedToken(parameters.ValidIssuer, "elevate-web"), parameters));
        Assert.False(Validate(CreateToken(parameters.ValidIssuer, "elevate-web", otherKey, DateTime.UtcNow.AddMinutes(5)), parameters));
        Assert.False(Validate(CreateToken("http://localhost:8081/realms/other-realm", "elevate-web", trustedKey, DateTime.UtcNow.AddMinutes(5)), parameters));
    }

    [Fact]
    public void ProgramUsesOidcDiscoveryJwksExactIssuerClientAndHttpsOutsideRecovery()
    {
        var program = Read("Will-Server-master", "WillApp.Server", "Program.cs");

        Assert.Contains("options.MetadataAddress = metadataAddress;", program);
        Assert.Contains("options.RequireHttpsMetadata = false;", program);
        Assert.Contains("options.RequireHttpsMetadata = true;", program);
        Assert.Contains("ValidIssuer = issuer", program);
        Assert.Contains("Token was not issued for the expected local recovery client.", program);
        Assert.Contains("Token was not issued for the expected client.", program);
        Assert.DoesNotContain("IssuerSigningKey = RSAKeyConfig.Create", program);
    }

    [Fact]
    public void CorsAllowsLocalFrontendOnlyAndDoesNotPermitWildcardCredentials()
    {
        var program = Read("Will-Server-master", "WillApp.Server", "Program.cs");
        var compose = Read("docker-compose.recovery.yml");

        Assert.Contains("http://localhost:5080", program);
        Assert.Contains("WILLAPP_CORS_ALLOWED_ORIGINS", compose);
        Assert.DoesNotContain("SetIsOriginAllowed(origin => true)", program);
        Assert.DoesNotContain("AllowAnyOrigin()", program);
    }

    [Fact]
    public void RecordLevelAuthorizationIsCentralAndControllerEnforced()
    {
        var service = Read("Will-Server-master", "WillApp.Server", "Security", "RecordAuthorizationService.cs");
        var controllers = string.Join('\n', new[]
        {
            Read("Will-Server-master", "WillApp.Server", "Controllers", "Customers", "Queries", "CustomerController", "GetCustomerController.cs"),
            Read("Will-Server-master", "WillApp.Server", "Controllers", "Customers", "Queries", "CustomerDocumentsController", "CustomerDocumentsController.cs"),
            Read("Will-Server-master", "WillApp.Server", "Controllers", "Documents", "Queries", "DownloadDocument", "DownloadController.cs"),
            Read("Will-Server-master", "WillApp.Server", "Controllers", "Documents", "Commands", "UploadDocument", "UploadDocumentController.cs"),
            Read("Will-Server-master", "WillApp.Server", "Controllers", "Documents", "Commands", "Delete", "DeleteDocumentController.cs"),
            Read("Will-Server-master", "WillApp.Server", "Controllers", "Flows", "Commands", "UpdateFlowStage", "UpdateFlowStageController.cs"),
            Read("Will-Server-master", "WillApp.Server", "Controllers", "Customers", "Commands", "Assign", "AssignController.cs")
        });

        Assert.Contains("CanAccessCustomerAsync", service);
        Assert.Contains("CanAccessDocumentAsync", service);
        Assert.Contains("CanAccessFlowControlAsync", service);
        Assert.Contains("CanAccessFlowItemAsync", service);
        Assert.Contains("CanManageAllAsync", service);
        Assert.Contains("return Forbid();", controllers);
        Assert.Contains("a.Active && a.ManageAll", service);
        Assert.Contains("c.AssignedTo == accountId", service);
    }

    [Fact]
    public void SafeErrorsAndFrontendSecurityHeadersAreConfigured()
    {
        var handler = Read("Will-Server-master", "WillApp.Server", "Shared", "Handlers", "GlobalExceptionHandler.cs");
        var nginx = Read("willapp-client-master", "docker", "nginx.conf");

        Assert.Contains("RequestId", handler);
        Assert.Contains("An unexpected error occurred.", handler);
        Assert.DoesNotContain("exception.Message", handler);
        Assert.Contains("Content-Security-Policy", nginx);
        Assert.Contains("X-Content-Type-Options nosniff", nginx);
        Assert.Contains("Referrer-Policy same-origin", nginx);
        Assert.Contains("Permissions-Policy", nginx);
        Assert.DoesNotContain("Strict-Transport-Security", nginx);
    }

    [Fact]
    public void ContainerRecoveryAddsNoNewPrivilegesWithoutEmbeddingSecrets()
    {
        var compose = Read("docker-compose.recovery.yml");
        var apiDockerfile = Read("Will-Server-master", "Dockerfile.recovery");
        var frontendDockerfile = Read("willapp-client-master", "Dockerfile.recovery");

        Assert.Contains("no-new-privileges:true", compose);
        Assert.Contains("USER app", apiDockerfile);
        Assert.DoesNotContain("AWSSecretKey:", apiDockerfile);
        Assert.DoesNotContain("AWSSecretKey:", frontendDockerfile);
    }

    private static TokenValidationParameters CreateValidationParameters(string issuer, string audience, SecurityKey signingKey)
        => new()
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            NameClaimType = "sub"
        };

    private static string CreateToken(string? issuer, string audience, SecurityKey signingKey, DateTime expires)
    {
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = issuer,
            Audience = audience,
            Subject = new ClaimsIdentity([new Claim("sub", "1d8a851c-7f1d-4c05-a9aa-0cffb0df53e9")]),
            NotBefore = DateTime.UtcNow.AddMinutes(-10),
            Expires = expires,
            SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.RsaSha256)
        };

        var handler = new JwtSecurityTokenHandler();
        return handler.WriteToken(handler.CreateToken(descriptor));
    }

    private static string CreateUnsignedToken(string? issuer, string audience)
    {
        var token = new JwtSecurityToken(
            issuer,
            audience,
            [new Claim("sub", "1d8a851c-7f1d-4c05-a9aa-0cffb0df53e9")],
            expires: DateTime.UtcNow.AddMinutes(5));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static bool Validate(string token, TokenValidationParameters parameters)
    {
        try
        {
            new JwtSecurityTokenHandler().ValidateToken(token, parameters, out _);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static string Read(params string[] path)
        => File.ReadAllText(Path.Combine([RepositoryRoot, .. path]));
}
