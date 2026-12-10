using services.Templates.AccountsTemplates;
using services.Templates.AccountsTemplates.Accounts.CapabilitiesHeadquarter;
using services.Templates.AccountsTemplates.Accounts.Companies;
using services.Templates.AccountsTemplates.Accounts.Governmentals;
using services.Templates.AccountsTemplates.Accounts.Speakers;
using services.Templates.AccountsTemplates.AccountTemplateFactory;
using services.Templates.AccountsTemplates.Service;

namespace api.Extensions.ServiceCollection;

public static class AccountTemplatesExtensions
{
    public static IServiceCollection AddAccountTemplatesExtensions(this IServiceCollection services)
    {
        services.AddScoped<IAccountHtmlTemplateGenerator, CapabilitiesHeadquarterArHtmlTemplate>();
        services.AddScoped<IAccountHtmlTemplateGenerator, CapabilitiesHeadquarterEnHtmlTemplate>();

        services.AddScoped<IAccountHtmlTemplateGenerator, CompaniesArHtmlTemplate>();
        services.AddScoped<IAccountHtmlTemplateGenerator, CompaniesEnHtmlTemplate>();

        services.AddScoped<IAccountHtmlTemplateGenerator, GovernmentalArHtmlTemplate>();
        services.AddScoped<IAccountHtmlTemplateGenerator, GovernmentalEnHtmlTemplate>();

        services.AddScoped<IAccountHtmlTemplateGenerator, SpeakerArHtmlTemplate>();
        services.AddScoped<IAccountHtmlTemplateGenerator, SpeakerEnHtmlTemplate>();

        services.AddScoped<IAccountTemplateFactory, AccountTemplateFactory>();
        services.AddScoped<IAccountsTemplatesService, AccountsTemplatesService>();
        return services;
    }
}
