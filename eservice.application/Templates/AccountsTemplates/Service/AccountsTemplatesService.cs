using Core.Models.FileUpload;
using Newtonsoft.Json;
using Services.FileUpload;
using services.HtmlToPdf;
using services.Templates.AccountsTemplates.AccountTemplateFactory;
using static core.Enum.Enum;

namespace services.Templates.AccountsTemplates.Service;

public class AccountsTemplatesService : IAccountsTemplatesService
{
    private readonly IAccountTemplateFactory _accountTemplateFactory;
    private readonly IPdfGenerator _pdfGenerator;
    private readonly IFileUploadService _fileUploadService;

    public AccountsTemplatesService(
        IAccountTemplateFactory templateFactory,
        IPdfGenerator pdfGenerator,
        IFileUploadService fileUploadService
    )
    {
        _accountTemplateFactory = templateFactory;
        _pdfGenerator = pdfGenerator;
        _fileUploadService = fileUploadService;
    }

    public async Task<string?> GenerateAsync(EntityTypesEnum accountType, TemplateLanguage lang, int accountId)
    {
        try
        {
            IAccountHtmlTemplateGenerator? template = _accountTemplateFactory.Get(accountType, lang);
            if (template is null)
                return default;

            var html = await template.GenerateAsync(accountId, accountType);
            var bytes = _pdfGenerator.Generate(html);
            var base64 = Convert.ToBase64String(bytes);

            var result = await _fileUploadService.Upload(
                new FileUploadModel
                {
                    Name = $"Account-{accountType}-{lang}.pdf",
                    MimeType = "application/pdf",
                    Stream = base64,
                }
            );

            return JsonConvert.DeserializeObject<FileUploadResult>(result)?.FileID;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}
