using System.Globalization;
using core.Entities.Services.Summit.Conferences.New;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using services.Helper;
using services.Modules.services.Shared.ApplicationRequestShared;
using services.QRCode;
using static core.Enum.Enum;

namespace services.Templates.Services_Templates.Summit.Conferences;

public class ConferenceHtmlTemplate : IHtmlTemplateGenerator
{
    private readonly IGenericRepository<Conference> _repository;
    private readonly IWebHostEnvironment _env;
    private readonly IApplicationRequestSharedService _applicationRequestSharedService;
    private readonly IQrCodeService _qrCodeService;

    public ConferenceHtmlTemplate(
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
    public TemplateLanguage Language => TemplateLanguage.Ar;
    private string HeaderName => "ترخيص إقامة مؤتمرات";
    private string HeaderNameInData => "المؤتمر";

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
            .Include(x => x.LocationCategory)
            .FirstOrDefault();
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
        <span class=""value"">{(data.IsLocationCategoryPermenant ? "دائم" : "مؤقت")}</span>
    </td>
</tr>
</table>
<!-- ROW 3 -->
<table style=""margin-bottom:8px;"">
<tr>
    <td style=""width:50%;"">
        <span class=""label"">الموقع :</span>
        <span class=""value"">{data.Location?.NameAr ?? data.LocationDescription}</span>
    </td>
    <td style=""width:50%;"">
        <span class=""label"">التصنيف :</span>
        <span class=""value"">{(data.IsLocalEvent ? "محلي" : "دولي")}</span>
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
        <span class=""value"">{data.CityObject.SubLookupAr}</span>
    </td>
    <td style=""width:50%;"">
        <span class=""label"">المنطقة :</span>
        <span class=""value"">{data.RegionObject.LookupAr}</span>
    </td>
</tr>
</table>

<!-- ROW 6 -->
<table style=""margin-bottom:8px;"">
<tr>
    <td style=""width:50%;"">
        <span class=""label"">ساعات العمل :</span>
        <span class=""value"">{data.TimeFrom.ToString("hh:mm tt", new CultureInfo("ar-SA"))}  - {data.TimeTo.ToString("hh:mm tt", new CultureInfo("ar-SA"))} </span>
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
       اجتماع علمي يناقش موضوعا محددا في عدد من المحاور، يقدم المشاركين المختصين فيه أبحاث وأوراق عمل محكمة تعتمد من اللجنة العلمية للمؤتمر، ويختتم المؤتمر أعماله بتوصيات، ولا يتطلب تنظيم المؤتمر الاستمرارية، أو التواتر السنوي في تنظيمه، أو تحديد زمن معين له خلال السنة. وقد يشمل المؤتمر تنظيم معرض مصاحب للرعاة والداعمين والمتعاونين فقط، وعادة يكون فيها تغطية إعلامية
    </div>
</div>

<!-- TERMS -->
<div style=""margin-bottom:24px;"">
    <div class=""label"" style=""margin-bottom:8px;"">الشروط العامة</div>
    <ul style=""margin:8px 0;"">
        <li>يخضع هذا الترخيص لقواعد وإجراءات إقامة المؤتمرات المعتمدة برقم (19645) وتاريخ 25/12/1437هـ.</li>
        <li>يجب مراعاة أنظمة الجهات الحكومية ذات العلاقة.</li>
        <li>الفعاليات الترفيهية والثقافية لا تندرج ضمن فعاليات الأعمال، ويجب الحصول على الموافقات من الجهات ذات الاختصاص.</li>
        <li style=""color:#b42318;"">منظم الفعالية مسؤول بشكل كامل أمام الجهات الحكومية، ولايجوز إحالة الرخصة من الباطن أو بيعها للغير.</li>
    </ul>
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
