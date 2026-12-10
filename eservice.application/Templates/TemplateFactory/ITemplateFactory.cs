using static core.Enum.Enum;

namespace services.Templates.TemplateFactory;

public interface ITemplateFactory
{
    IHtmlTemplateGenerator Get(ServiceType type, TemplateLanguage language);
}
