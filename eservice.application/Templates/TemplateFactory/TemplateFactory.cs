using static core.Enum.Enum;

namespace services.Templates.TemplateFactory;

public class TemplateFactory : ITemplateFactory
{
    private readonly IEnumerable<IHtmlTemplateGenerator> _templates;

    public TemplateFactory(IEnumerable<IHtmlTemplateGenerator> templates)
    {
        _templates = templates;
    }

    public IHtmlTemplateGenerator Get(ServiceType type, TemplateLanguage language)
    {
        var template = _templates.FirstOrDefault(t => t.ServiceType == type && t.Language == language);

        if (template == null)
            return null;

        return template;
    }
}

