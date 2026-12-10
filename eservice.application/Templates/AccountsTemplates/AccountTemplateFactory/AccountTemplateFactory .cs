using static core.Enum.Enum;

namespace services.Templates.AccountsTemplates.AccountTemplateFactory;

public class AccountTemplateFactory : IAccountTemplateFactory
{
    private static readonly Dictionary<EntityTypesEnum, EntityTypesEnum> _templateAliases =
        new() { [EntityTypesEnum.OrganizingEntitiesAndCompanies] = EntityTypesEnum.Company };

    private readonly IEnumerable<IAccountHtmlTemplateGenerator> _templates;

    public AccountTemplateFactory(IEnumerable<IAccountHtmlTemplateGenerator> templates)
    {
        _templates = templates;
    }

    public IAccountHtmlTemplateGenerator? Get(EntityTypesEnum type, TemplateLanguage lang)
    {
        var templateType = _templateAliases.TryGetValue(type, out var alias) ? alias : type;
        return _templates.FirstOrDefault(t => t.AccountType == templateType && t.Language == lang);
    }
}
