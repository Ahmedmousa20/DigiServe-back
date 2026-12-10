using static core.Enum.Enum;

namespace services.Templates;
public interface IHtmlTemplateGenerator
{
    ServiceType ServiceType { get; }
    TemplateLanguage Language { get; }

    Task<string> GenerateAsync(string requestNumber, string licenseNumber, DateTime licenseDate);
}
