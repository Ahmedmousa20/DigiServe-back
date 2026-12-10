using static core.Enum.Enum;

namespace services.Templates.AccountsTemplates.Service;

public interface IAccountsTemplatesService
{
    Task<string?> GenerateAsync(EntityTypesEnum accountType, TemplateLanguage lang, int accountId);
}
