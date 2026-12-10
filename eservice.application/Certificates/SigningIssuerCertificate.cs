using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.IdentityModel.Tokens;

namespace Services.Certificates;

public class SigningIssuerCertificate : IDisposable
{
    private readonly RSA rsa;
    IWebHostEnvironment _WebHostEnvironment;

    public SigningIssuerCertificate(IWebHostEnvironment WebHostEnvironment)
    {
        rsa = RSA.Create();
        _WebHostEnvironment = WebHostEnvironment;
    }

    public RsaSecurityKey GetIssuerSigningKey()
    {
        string path = _WebHostEnvironment.ContentRootPath;
        var publicKeyPath = Path.Combine(path, "AuthenticationKeys", "public_key.pem");

        string publicKey = File.ReadAllText(publicKeyPath);
        rsa.ImportFromPem(publicKey.ToCharArray());

        return new RsaSecurityKey(rsa);
    }

    public void Dispose()
    {
        rsa?.Dispose();
    }
}
