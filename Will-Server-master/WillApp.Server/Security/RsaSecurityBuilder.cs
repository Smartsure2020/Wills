using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

namespace WillApp.Server.Security;

public static class RsaKeyBuilder
{
    private static readonly string rsa = "";

    public static RsaSecurityKey BuildRSAKey(IWebHostEnvironment _env)
    {
        RSA rsa = RSA.Create();

        if (_env.IsDevelopment())
        {
            rsa.ImportSubjectPublicKeyInfo(
                source: Convert.FromBase64String(RsaKeyBuilder.rsa),
                bytesRead: out _
            );
        }
        else
        {
            rsa.ImportSubjectPublicKeyInfo(
                source: Convert.FromBase64String(RsaKeyBuilder.rsa),
                bytesRead: out _
            );
        }

        var IssuerSigningKey = new RsaSecurityKey(rsa);
        return IssuerSigningKey;
    }
}