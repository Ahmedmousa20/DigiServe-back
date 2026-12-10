using static core.Enum.Enum;

namespace services.Templates.License;

public interface ILicenseService
{
    Task<string?> GenerateAsync(ServiceType serviceType, string requestNumber, string licenseNumber, DateTime licenseDate, TemplateLanguage language);
}
