using Microsoft.Extensions.Configuration;
using QRCoder;

namespace services.QRCode;

public class QrCodeService(IConfiguration configuration) : IQrCodeService
{

    public string BuildUrl(string identifier) => configuration["QR_CODE:URL_PREFIX"] + "/license-verify/" + identifier;

    public string GenerateBase64(string identifier)
    {
        var url = BuildUrl(identifier);

        using var qrGenerator = new QRCodeGenerator();

        var qrData = qrGenerator.CreateQrCode(
            url,
            QRCodeGenerator.ECCLevel.Q);

        var qrCode = new PngByteQRCode(qrData);

        byte[] bytes = qrCode.GetGraphic(20);

        return Convert.ToBase64String(bytes);
    }
}
