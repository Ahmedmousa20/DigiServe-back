using System.Globalization;
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
using Microsoft.AspNetCore.Hosting;
using services.Helper;
using services.Modules.services.Shared.ApplicationRequestShared;
using services.QRCode;
using static core.Enum.Enum;

namespace services.Templates.Services_Templates.Meetings.Gatherings;

public class GatheringHtmlTemplate : IHtmlTemplateGenerator
{
    private readonly IGatheringRepository _repository;
    private readonly IWebHostEnvironment _env;
    private readonly IApplicationRequestSharedService _applicationRequestSharedService;
    private readonly IQrCodeService _qrCodeService;

    public GatheringHtmlTemplate(IGatheringRepository repository, IQrCodeService qrCodeService, IWebHostEnvironment env, IApplicationRequestSharedService applicationRequestSharedService)
    {
        _repository = repository;
        _env = env;
        _applicationRequestSharedService = applicationRequestSharedService;
        _qrCodeService = qrCodeService;
    }

    public ServiceType ServiceType => ServiceType.Gathering;
    public TemplateLanguage Language => TemplateLanguage.Ar;
    private string HeaderName => "ترخيص إقامة إجتماع";
    private string HeaderNameInData => "الاجتماع";

    public async Task<string> GenerateAsync(string requestNumber, string licenseNumber, DateTime licenseDate)
    {
        var data = await _repository.GetByIdForReviewByRequestNumberAsync(requestNumber);
        var qrcodeBase6 = _qrCodeService.GenerateBase64(licenseNumber);
        var imagesRootPath = Path.Combine(_env.WebRootPath, "Images");
        var (organizingEntityNameAr, organizingEntityNameEn) = await _applicationRequestSharedService.GetEntityNameByTypeAsync(data.LinkedAccount.EntityTypeId, data.LinkedAccount.Id);
        var (CeoNameAr, CeoNameEn) = await _applicationRequestSharedService.GetEntityCeoNameByTypeAsync(data.LinkedAccount.EntityTypeId, data.LinkedAccount.Id);
        var html =
            @$"
<!DOCTYPE html>
<html lang=""ar"" dir=""rtl"">
<head>
    <meta charset=""UTF-8"">
    <title>License</title>
    <style>
        body {{
            font-family: Arial, sans-serif;
            direction: rtl;
            text-align: right;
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
    <td style=""text-align:right;"">
        <img src=""file:///{imagesRootPath.Replace("\\", "/")}/conferences-logo.png"" />
    </td>
    <td style=""text-align:left;"">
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
        <span class=""label"">اسم الجهة المنظمة :</span>
        <span class=""value"">{organizingEntityNameAr}</span>
    </td>
    <td style=""width:50%;"">
        <span class=""label"">رقم الرخصة :</span>
        <span class=""value"">{licenseNumber}</span>
    </td>
</tr>
</table>

<!-- ROW 2 -->
<table style=""margin-bottom:8px;"">
<tr>
    <td style=""width:50%;"">
        <span class=""label"">رقم السجل التجاري :</span>
        <span class=""value"">{data.UnifiedNumber}</span>
    </td>
    <td style=""width:50%;"">
        <span class=""label"">تاريخ الرخصة :</span>
        <span class=""value"">{licenseDate.ToString("dd-MM-yyyy")}</span>
    </td>
</tr>
</table>

<!-- ROW 3 -->
<table style=""margin-bottom:8px;"">
<tr>
    <td style=""width:50%;"">
        <span class=""label"">اسم المدير التنفيذي :</span>
        <span class=""value"">{CeoNameAr ?? "-"}</span>
    </td>
    <td style=""width:50%;"">
        <span class=""label"">تصنيف الموقع :</span>
        <span class=""value"">موقع دائم</span>
    </td>
</tr>
<tr>
    <td style=""width:50%;"">
        <span class=""label"">الموقع :</span>
        <span class=""value"">{data.Location.NameAr}</span>
    </td>
</tr>
</table>

<!-- ROW 4 -->
<table style=""margin-bottom:8px;"">
<tr>
    <td style=""width:100%;"">
        <span class=""label"">اسم {HeaderNameInData} :</span>
        <span class=""value"">{data.NameAr}</span>
    </td>
</tr>
</table>

<!-- ROW 5 -->
<table style=""margin-bottom:8px;"">
<tr>
    <td style=""width:50%;"">
        <span class=""label"">المدينة / المحافظة :</span>
        <span class=""value"">{data.City.SubLookupAr}</span>
    </td>
    <td style=""width:50%;"">
        <span class=""label"">المنطقة :</span>
        <span class=""value"">{data.Region.LookupAr}</span>
    </td>
</tr>
</table>

<!-- ROW 6 -->
<table style=""margin-bottom:8px;"">
<tr>
    <td style=""width:50%;"">
        <span class=""label"">ساعات العمل :</span>
        <span class=""value"">{data.IssueAppointment.ToString("hh:mm tt", new CultureInfo("ar-SA"))}  - {data.DueAppointment.ToString("hh:mm tt", new CultureInfo("ar-SA"))} </span>
    </td>
    <td style=""width:50%;"">
        <span class=""label"">تاريخ {HeaderNameInData} :</span>
        <div class=""value"" style=""font-weight:normal;"">
            <div>من {GlobalFunction.FormatHijriDate(data.IssueDateHijri)} هـ الموافق {data.IssueDateGregorian.ToString("dd-MM-yyyy")} م</div>
            <div>إلى {GlobalFunction.FormatHijriDate(data.DueDateHijri)} هـ الموافق {data.DueDateGregorian.ToString("dd-MM-yyyy")} م</div>
        </div>
    </td>
</tr>
</table>

<!-- ROW 7 -->
<table style=""margin-bottom:8px;"">
<tr>
    <td style=""width:50%;"">
        <span class=""label"">عدد الحضور المتوقع من خارج المملكة :</span>
        <span class=""value"">({data.InternationalAttendeesNumber})</span>
    </td>
    <td style=""width:50%;"">
        <span class=""label"">عدد الحضور المتوقع من داخل المملكة :</span>
        <span class=""value"">({data.LocalAttendeesNumber})</span>
    </td>
</tr>
</table>

<!-- ROW 8 -->
<table style=""margin-bottom:8px;"">
<tr>
    <td style=""width:50%;"">
        <span class=""label"">اسم مدير الفعالية :</span>
        <span class=""value"">{data.EventManager.FullNameAr}</span>
    </td>
    <td style=""width:50%;"">
        <span class=""label"">الجوال :</span>
        <span class=""value"">{data.EventManager.PhoneNumber}</span>
    </td>
</tr>
</table>

<!-- ROW 9 -->
<table style=""margin-bottom:16px;"">
<tr>
    <td style=""width:100%;"">
        <span class=""label"">البريد الالكتروني :</span>
        <span class=""value"">{data.EventManager.Email}</span>
    </td>
</tr>
</table>

<!-- DESCRIPTION -->
<div style=""margin-bottom:16px;"">
    <div class=""label"" style=""margin-bottom:8px;"">{HeaderNameInData}</div>
    <div class=""value"">
        مناسبة مؤسسية ومنظمة تهدف إلى التقاء أشخاصاً مرتبطين بها، تقيمها الجهات الحكومية أو الخاصة أو الجمعيات أو المنظمات الدولية، وتعقد خارج مقر العمل المعتاد.
    </div>
</div>

<!-- TERMS -->
<div style=""font-family:IBM Plex Sans Arabic; font-size:14px; line-height:18px; color: #6c737f; padding:6px 0; margin: 16px 0;"">
    الشروط العامة
</div>
<div style=""font-family:IBM Plex Sans Arabic; font-size:16px; line-height:18px; color:#161616;"">
  <div style=""margin:0 0 6px 0;"">- يخضع هذا الترخيص لقواعد وإجراءات إقامة المحاضرات والدورات التدريبية والاجتماعات وورش العمل المعتمدة برقم (7716) بتاريخ 20/04/1439 ه.</div>
  <div style=""margin:0 0 6px 0;"">- يجب مراعاة أنظمة الجهات الحكومية ذات العلاقة.</div>
  <div style=""margin:0 0 6px 0;"">- الفعاليات الترفيهية والثقافية لا تندرج ضمن فعاليات الأعمال، ويجب الحصول على الموافقات من الجهات ذات الاختصاص.</div>
  <div style=""margin:0 0 0 0; color:#b42318;"">- منظم الفعالية مسؤول بشكل كامل أمام الجهات الحكومية، ولا يجوز إحالة الرخصة من الباطن أو بيعها لغير.</div>
</div>

<!-- FOOTER -->
<table>
<tr>
    <td style=""text-align:right;"">
        <img src=""data:image/png;base64,{qrcodeBase6}"" style=""width:80px;height:80px;"" />
    </td>
    <td style=""text-align:left;"">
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
