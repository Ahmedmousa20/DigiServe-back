using DinkToPdf;
using DinkToPdf.Contracts;
using services.HtmlToPdf;
using services.QRCode;
using services.Templates;
using services.Templates.License;
using services.Templates.Services_Templates.Exhibition.Commercials;
using services.Templates.Services_Templates.Exhibition.Consumptives;
using services.Templates.Services_Templates.Exhibition.Informatives;
using services.Templates.Services_Templates.Meetings.Gatherings;
using services.Templates.Services_Templates.Meetings.Internships;
using services.Templates.Services_Templates.Meetings.Lecture;
using services.Templates.Services_Templates.Meetings.Workshop;
using services.Templates.Services_Templates.Summit.AccompanyingCommercials;
using services.Templates.Services_Templates.Summit.AccompanyingConsumptives;
using services.Templates.Services_Templates.Summit.Conferences;
using services.Templates.Services_Templates.Summit.Forums;
using services.Templates.Services_Templates.Summit.Seminars;
using services.Templates.TemplateFactory;

namespace api.Extensions.ServiceCollection;

public static class LicenseTemplatesExtensions
{
    public static IServiceCollection AddLicenseTemplatesExtensions(this IServiceCollection services)
    {
        // DinkToPdf configuration
        services.AddSingleton<IConverter>(new SynchronizedConverter(new PdfTools()));

        services.AddScoped<IHtmlTemplateGenerator, WorkshopHtmlTemplate>();
        services.AddScoped<IHtmlTemplateGenerator, WorkshopHtmlTemplateEn>();

        services.AddScoped<IHtmlTemplateGenerator, LectureHtmlTemplate>();
        services.AddScoped<IHtmlTemplateGenerator, LectureHtmlTemplateEn>();

        services.AddScoped<IHtmlTemplateGenerator, InternshipHtmlTemplate>();
        services.AddScoped<IHtmlTemplateGenerator, InternshipHtmlTemplateEn>();

        services.AddScoped<IHtmlTemplateGenerator, GatheringHtmlTemplate>();
        services.AddScoped<IHtmlTemplateGenerator, GatheringHtmlTemplateEn>();

        services.AddScoped<IHtmlTemplateGenerator, CommercialHtmlTemplate>();
        services.AddScoped<IHtmlTemplateGenerator, CommercialHtmlTemplateEn>();

        services.AddScoped<IHtmlTemplateGenerator, ConsumptiveHtmlTemplate>();
        services.AddScoped<IHtmlTemplateGenerator, ConsumptiveHtmlTemplateEn>();

        services.AddScoped<IHtmlTemplateGenerator, InformativeHtmlTemplate>();
        services.AddScoped<IHtmlTemplateGenerator, InformativeHtmlTemplateEn>();

        services.AddScoped<IHtmlTemplateGenerator, AccompanyingCommercialHtmlTemplate>();
        services.AddScoped<IHtmlTemplateGenerator, AccompanyingCommercialHtmlTemplateEn>();

        services.AddScoped<IHtmlTemplateGenerator, AccompanyingConsumptiveHtmlTemplate>();
        services.AddScoped<IHtmlTemplateGenerator, AccompanyingConsumptiveHtmlTemplateEn>();

        services.AddScoped<IHtmlTemplateGenerator, ConferenceHtmlTemplate>();
        services.AddScoped<IHtmlTemplateGenerator, ConferenceHtmlTemplateEn>();

        services.AddScoped<IHtmlTemplateGenerator, ForumHtmlTemplate>();
        services.AddScoped<IHtmlTemplateGenerator, ForumHtmlTemplateEn>();

        services.AddScoped<IHtmlTemplateGenerator, ForumHtmlTemplate>();
        services.AddScoped<IHtmlTemplateGenerator, ForumHtmlTemplateEn>();

        services.AddScoped<IHtmlTemplateGenerator, SeminarHtmlTemplate>();
        services.AddScoped<IHtmlTemplateGenerator, SeminarHtmlTemplateEn>();

        services.AddScoped<ITemplateFactory, TemplateFactory>();
        services.AddScoped<IPdfGenerator, PdfGenerator>();
        services.AddScoped<ILicenseService, LicenseService>();
        services.AddScoped<IQrCodeService, QrCodeService>();
        return services;
    }
}
