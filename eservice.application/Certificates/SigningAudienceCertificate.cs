using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.IdentityModel.Tokens;

namespace Services.Certificates;

public class SigningAudienceCertificate : IDisposable
{
    private readonly RSA rsa;
    IWebHostEnvironment _WebHostEnvironment;

    public SigningAudienceCertificate(IWebHostEnvironment WebHostEnvironment)
    {
        rsa = RSA.Create();
        _WebHostEnvironment = WebHostEnvironment;
    }

    public SigningCredentials GetAudienceSigningKey()
    {
        string path = _WebHostEnvironment.ContentRootPath;
        var privateKeyPath = Path.Combine(path, "AuthenticationKeys", "private_key.pem");
        string privateKey = File.ReadAllText(privateKeyPath);
        rsa.ImportFromPem(privateKey.ToCharArray());

        return new SigningCredentials(key: new RsaSecurityKey(rsa), algorithm: SecurityAlgorithms.RsaSha256);
    }

    public void Dispose()
    {
        rsa?.Dispose();
    }
}
