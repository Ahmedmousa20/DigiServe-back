using static core.Enum.Enum;

namespace services.Templates.AccountsTemplates.AccountTemplateFactory;

public interface IAccountTemplateFactory
{
    IAccountHtmlTemplateGenerator? Get(EntityTypesEnum type, TemplateLanguage lang);
}
