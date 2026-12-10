using core.Entities.Services.Summit.Conferences.New;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using services.Helper;
using services.Modules.services.Shared.ApplicationRequestShared;
using services.QRCode;
using static core.Enum.Enum;

namespace services.Templates.Services_Templates.Summit.Conferences;

public class ConferenceHtmlTemplateEn : IHtmlTemplateGenerator
{
    private readonly IGenericRepository<Conference> _repository;
    private readonly IWebHostEnvironment _env;
    private readonly IApplicationRequestSharedService _applicationRequestSharedService;
    private readonly IQrCodeService _qrCodeService;

    public ConferenceHtmlTemplateEn(
        IGenericRepository<Conference> repository,
        IQrCodeService qrCodeService,
        IWebHostEnvironment env,
        IApplicationRequestSharedService applicationRequestSharedService
    )
    {
        _repository = repository;
        _env = env;
        _applicationRequestSharedService = applicationRequestSharedService;
        _qrCodeService = qrCodeService;
    }

    public ServiceType ServiceType => ServiceType.Conference;
    public TemplateLanguage Language => TemplateLanguage.En;
    private string HeaderName => "License to Conduct a Conference";
    private string HeaderNameInData => "Conference";

    public async Task<string> GenerateAsync(string requestNumber, string licenseNumber, DateTime licenseDate)
    {
        var data = (await _repository.SetEntity())
            .Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.CityObject)
            .Include(x => x.RegionObject)
            .Include(x => x.Location)
            .Include(x => x.LinkedAccount)
            .ThenInclude(l => l.Company)
            .Include(x => x.EventManager)
            .FirstOrDefault();
        var qrcodeBase6 = _qrCodeService.GenerateBase64(licenseNumber);
        var imagesRootPath = Path.Combine(_env.WebRootPath, "Images");
        var (organizingEntityNameAr, organizingEntityNameEn) = await _applicationRequestSharedService.GetEntityNameByTypeAsync(data.LinkedAccount.EntityTypeId, data.LinkedAccount.Id);
        var (CeoNameAr, CeoNameEn) = await _applicationRequestSharedService.GetEntityCeoNameByTypeAsync(data.LinkedAccount.EntityTypeId, data.LinkedAccount.Id);
        var html =
            @$"
<!DOCTYPE html>
<html lang=""en"" dir=""ltr"">
<head>
    <meta charset=""UTF-8"">
    <title>License</title>
    <style>
        body {{
            font-family: Arial, sans-serif;
            direction: ltr;
            text-align: left;
        }}

        table {{
            width: 100%;
            border-collapse: collapse;
        }}

        .label {{
            color: #6c737f;
            font-size: 14px;
        }}

        .value {{
            color: #161616;
            font-size: 16px;
            font-weight: 600;
        }}
    </style>
</head>
<body>

<div style=""padding:72px 24px 24px; max-width:1024px; margin:0 auto;"">

<div style=""padding:40px 64px; border:1px solid #d2d6db; border-radius:8px;
background-image:url('file:///{imagesRootPath.Replace("\\", "/")}/LicenseBackground.png');
background-repeat:no-repeat;
background-size:100% 100%;"">

<!-- HEADER LOGOS -->
<table style=""margin-bottom:20px;"">
<tr>
    <td style=""text-align:left;"">
        <img src=""file:///{imagesRootPath.Replace("\\", "/")}/conferences-logo.png"" />
    </td>
    <td style=""text-align:right;"">
        <img src=""file:///{imagesRootPath.Replace("\\", "/")}/saudi-vision-2030-logo.png"" />
    </td>
</tr>
</table>

<h3 style=""text-align:center; font-size:20px; font-weight:bold; margin-bottom:24px;"">
{HeaderName}
</h3>

<!-- ROW 1 -->
<table style=""margin-bottom:8px;"">
<tr>
    <td style=""width:50%;"">
        <span class=""label"">Organizing Entity Name:</span>
        <span class=""value"">{organizingEntityNameEn}</span>
    </td>
    <td style=""width:50%;"">
        <span class=""label"">License Number:</span>
        <span class=""value"">{licenseNumber}</span>
    </td>
</tr>
</table>

<!-- ROW 2 -->
<table style=""margin-bottom:8px;"">
<tr>
    <td style=""width:50%;"">
        <span class=""label"">Conference Registration No.:</span>
        <span class=""value"">{data.UnifiedNumber}</span>
    </td>
    <td style=""width:50%;"">
        <span class=""label"">License Date:</span>
        <span class=""value"">{licenseDate.ToString("dd-MM-yyyy")}</span>
    </td>
</tr>
</table>
<!-- ROW 3 -->
<table style=""margin-bottom:8px;"">
<tr>
    <td style=""width:50%;"">
        <span class=""label"">Chief Executive Officer:</span>
        <span class=""value"">{CeoNameEn ?? "-"}</span>
    </td>
    <td style=""width:50%;"">
        <span class=""label"">Location Classification :</span>
        <span class=""value"">{(data.IsLocationCategoryPermenant ? "Permanent" : "Temporary")}</span>
    </td>
</tr>
</table>
<!-- ROW 3 -->
<table style=""margin-bottom:8px;"">
<tr>
    <td style=""width:50%;"">
        <span class=""label"">Location:</span>
        <span class=""value"">{data.Location?.NameEn ?? data.LocationDescription}</span>
    </td>
    <td style=""width:50%;"">
        <span class=""label"">Classification:</span>
        <span class=""value"">{(data.IsLocalEvent ? "Local" : "International")}</span>
    </td>
</tr>
</table>

<!-- ROW 4 -->
<table style=""margin-bottom:8px;"">
<tr>
    <td style=""width:100%;"">
        <span class=""label"">{HeaderNameInData} Name:</span>
        <span class=""value"">{data.NameEn}</span>
    </td>
</tr>
</table>

<!-- ROW 5 -->
<table style=""margin-bottom:8px;"">
<tr>
    <td style=""width:50%;"">
        <span class=""label"">City / Governorate:</span>
        <span class=""value"">{data.CityObject.SubLookupEn}</span>
    </td>
    <td style=""width:50%;"">
        <span class=""label"">Region:</span>
        <span class=""value"">{data.RegionObject.LookupEn}</span>
    </td>
</tr>
</table>

<!-- ROW 6 -->
<table style=""margin-bottom:8px;"">
<tr>
    <td style=""width:50%;"">
        <span class=""label"">Working Hours:</span>
        <span class=""value"">
            {data.TimeFrom.ToString("hh:mm tt")} - 
            {data.TimeTo.ToString("hh:mm tt")}
        </span>
    </td>
    <td style=""width:50%;"">
        <span class=""label"">{HeaderNameInData} Date:</span>
        <div class=""value"" style=""font-weight:normal;"">
            <div>From {GlobalFunction.FormatHijriDate(data.IssueDateHijri)} AH 
            - {data.IssueDateGregorian.ToString("dd-MM-yyyy")} AD</div>
            <div>To {GlobalFunction.FormatHijriDate(data.DueDateHijri)} AH 
            - {data.DueDateGregorian.ToString("dd-MM-yyyy")} AD</div>
        </div>
    </td>
</tr>
</table>

<!-- ROW 7 -->
<table style=""margin-bottom:8px;"">
<tr>
    <td style=""width:50%;"">
        <span class=""label"">Expected International Attendees:</span>
        <span class=""value"">({data.InternationalAttendeesNumber})</span>
    </td>
    <td style=""width:50%;"">
        <span class=""label"">Expected Local Attendees:</span>
        <span class=""value"">({data.LocalAttendeesNumber})</span>
    </td>
</tr>
</table>

<!-- ROW 8 -->
<table style=""margin-bottom:8px;"">
<tr>
    <td style=""width:50%;"">
        <span class=""label"">Event Manager Name:</span>
        <span class=""value"">{data.EventManager.FullNameEn}</span>
    </td>
    <td style=""width:50%;"">
        <span class=""label"">Mobile Number:</span>
        <span class=""value"">{data.EventManager.PhoneNumber}</span>
    </td>
</tr>
</table>

<!-- ROW 9 -->
<table style=""margin-bottom:16px;"">
<tr>
    <td style=""width:100%;"">
        <span class=""label"">Email Address:</span>
        <span class=""value"">{data.EventManager.Email}</span>
    </td>
</tr>
</table>

<!-- DESCRIPTION -->
<div style=""margin-bottom:16px;"">
    <div class=""label"" style=""margin-bottom:8px;"">{HeaderNameInData}</div>
    <div class=""value"">
        A scientific gathering that discusses a specific subject through several thematic tracks. Specialist participants present peer-reviewed research papers and working papers approved by the conference’s scientific committee. The conference concludes with a set of recommendations, Organizing a conference does not require continuity, annual recurrence, or a fixed time of year. It may also include an accompanying exhibition limited to sponsors, supporters, and collaborating entities. Conferences are typically covered by the media.

    </div>
</div>

<!-- TERMS -->
<div style=""font-family:IBM Plex Sans Arabic; font-size:14px; line-height:18px; color: #6c737f; padding:6px 0; margin: 16px 0;"">
    General Terms and Conditions
</div>
<div style=""font-family:IBM Plex Sans Arabic; font-size:16px; line-height:18px; color:#161616;"">
  <div style=""margin:0 0 6px 0;"">- This license is subject to the approved rules
      and procedures for holding conferences, No. (19645) dated
      25/12/1437 AH.</div>
  <div style=""margin:0 0 6px 0;"">- The regulations of the relevant government
      authorities must be observed.</div>
  <div style=""margin:0 0 6px 0;"">- Entertainment and cultural events do not
      fall under business events, and the necessary approvals must be obtained
      from the competent authorities.</div>
  <div style=""margin:0 0 0 0; color:#b42318;"">
      - The event organizer is fully responsible before the government
      authorities, and the license may not be subcontracted or sold to any
      third party.
  </div>
</div>

<!-- FOOTER -->
<table>
<tr>
    <td style=""text-align:left;"">
        <img src=""data:image/png;base64,{qrcodeBase6}"" style=""width:80px;height:80px;"" />
    </td>
    <td style=""text-align:right;"">
        <img src=""file:///{imagesRootPath.Replace("\\", "/")}/signature.png"" />
    </td>
</tr>
</table>

</div>
</div>

</body>
</html>
";

        return html;
    }
}
