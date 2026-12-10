using static core.Enum.Enum;

namespace services.Templates.AccountsTemplates;

public interface IAccountHtmlTemplateGenerator
{
    EntityTypesEnum AccountType { get; }
    TemplateLanguage Language { get; }
    Task<string> GenerateAsync(int accountId);

    /// <summary>
    /// Templates whose content varies by the requested entity type override this overload;
    /// the rest fall back to the type-agnostic one.
    /// </summary>
    Task<string> GenerateAsync(int accountId, EntityTypesEnum entityType) => GenerateAsync(accountId);
}
