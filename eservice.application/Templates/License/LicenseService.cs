using Core.Models.FileUpload;
using Newtonsoft.Json;
using services.HtmlToPdf;
using services.Templates.TemplateFactory;
using Services.FileUpload;
using static core.Enum.Enum;

namespace services.Templates.License;

public class LicenseService : ILicenseService
{
    private readonly ITemplateFactory _templateFactory;
    private readonly IPdfGenerator _pdfGenerator;
    private readonly IFileUploadService _fileUploadService;

    public LicenseService(
        ITemplateFactory templateFactory,
        IPdfGenerator pdfGenerator,
        IFileUploadService fileUploadService
    )
    {
        _templateFactory = templateFactory;
        _pdfGenerator = pdfGenerator;
        _fileUploadService = fileUploadService;
    }

    public async Task<string?> GenerateAsync(
        ServiceType serviceType,
        string requestNumber,
        string licenseNumber,
        DateTime licenseDate,
        TemplateLanguage language
    )
    {
        try
        {
            IHtmlTemplateGenerator? template = _templateFactory.Get(serviceType, language);
            if (template is null)
                return default;

            var html = await template.GenerateAsync(requestNumber, licenseNumber, licenseDate);
            var bytes = _pdfGenerator.Generate(html);
            var stream = Convert.ToBase64String(bytes);
            var result = await _fileUploadService.Upload(
                new FileUploadModel()
                {
                    Name = "License.pdf",
                    MimeType = "application/pdf",
                    Stream = stream,
                }
            );
            var docId = JsonConvert.DeserializeObject<FileUploadResult>(result)?.FileID;
            return docId;
        }
        catch (Exception ex)
        {
            return "LICENSE_NOT_GENERATED";
        }
    }
}
