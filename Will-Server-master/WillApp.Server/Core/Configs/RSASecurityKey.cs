using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

namespace WillApp.Server.Core.Configs;

public static class RSAKeyConfig
{
    private static readonly string dev_rsa = "";
    private static readonly string prod_rsa = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAqjcSTo2Zhq2RQQiWdgSTwLSfrZzWE85zSLt3ZCE+y5sl4hxBxTwmTPBsCgmpfReoI3xt7ciO2dvKQQsIdWjWQ96DJvpybfwRlpcxxG7VzUzYvoy34vtiEC6XtDkbDe018Itsl+R1sW8GDu9ZRB0IsDjmiDFjfmHiCm4p6oQ78DIMIEAsyXCVv5zmP7FsheIRyeiyPOWVxTQ0BAe8JIYKbNDalc6ZfZmMrN8ib5GQEuGicFxd2tGH7OwKqmWb8ohB1kjeNNodQ4jBgmGEH/6qOVSdVvw2nLpnxFHeVDIYH4GR3qKuLOT8i3WWbqTatFBQamSyU/dVOqUOBi9THs3GBQIDAQAB";

    public static RsaSecurityKey Create(IWebHostEnvironment _env)
    {
        RSA rsa = RSA.Create();

        if (_env.IsDevelopment())
        {
            rsa.ImportSubjectPublicKeyInfo(
                source: Convert.FromBase64String(prod_rsa),
                bytesRead: out _
            );
        }
        else
        {
            rsa.ImportSubjectPublicKeyInfo(
                source: Convert.FromBase64String(prod_rsa),
                bytesRead: out _
            );
        }

        var IssuerSigningKey = new RsaSecurityKey(rsa);
        return IssuerSigningKey;
    }
}