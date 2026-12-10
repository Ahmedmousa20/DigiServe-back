namespace services.QRCode;

public interface IQrCodeService
{
    string BuildUrl(string identifier);
    string GenerateBase64(string identifier);
}
