using System.Text.Encodings.Web;
using infra.Repository.Modules.Accounts.Speakers;
using Microsoft.AspNetCore.Hosting;
using static core.Enum.Enum;

namespace services.Templates.AccountsTemplates.Accounts.Speakers;

public class SpeakerArHtmlTemplate : IAccountHtmlTemplateGenerator
{
    private readonly ISpeakerRepository _repository;
    private readonly IWebHostEnvironment _env;

    public SpeakerArHtmlTemplate(ISpeakerRepository repository, IWebHostEnvironment env)
    {
        _repository = repository;
        _env = env;
    }

    public core.Enum.Enum.EntityTypesEnum AccountType => EntityTypesEnum.Speaker;

    public core.Enum.Enum.TemplateLanguage Language => TemplateLanguage.Ar;

    public async Task<string> GenerateAsync(int accountId)
    {
        var imagesRootPath = Path.Combine(_env.WebRootPath, "Images");
        var imagesRootPathUrl = imagesRootPath.Replace("\\", "/");

        var speaker = (
            await _repository.GetWithIncludesAndConditionAsync(
                x => x.FkLinkedAccountId == accountId,
                x => x.Nationality,
                x => x.Gender,
                x => x.Region,
                x => x.EducationLevel,
                x => x.ResidenceCountry
            )
        ).FirstOrDefault();

        speaker ??= new();

        string Enc(string? v) => HtmlEncoder.Default.Encode(v ?? string.Empty);

        return $@"
<!doctype html>
<html lang=""ar"" dir=""rtl"" xmlns=""http://www.w3.org/1999/xhtml"">
<head>
  <meta charset=""utf-8"" />
  <meta name=""viewport"" content=""width=device-width,initial-scale=1"" />
  <meta name=""x-apple-disable-message-reformatting"" />
  {AccountTemplateFonts.FontFaces(_env.WebRootPath)}

  <style>
    html, body {{ direction: rtl; }}
    body {{
      margin: 0;
      padding: 0;
      background: #fff;
      font-family: 'IBM Plex Sans Arabic', Tahoma, Arial, sans-serif;
      text-align: right;
    }}

    .card {{
      width: 976px;
      max-width: 976px;
      background: #fff;
      border: 1px solid #d2d6db;
      border-radius: 10px;
      overflow: hidden;
    }}

    .header {{
      background: #f9fafb;
      padding: 16px 48px;
    }}

    .title {{
      font-size: 16px;
      line-height: 18px;
      color: #14573a;
      font-weight: 700;
      padding: 6px 0;
    }}

    .subtitle {{
      font-size: 12px;
      line-height: 18px;
      color: #161616;
      font-weight: 600;
      padding: 6px 0;
    }}

    .muted {{ color: #6c737f; font-size: 12px; }}
    .value {{ color: #161616; font-size: 12px; font-weight: 600; }}

    .section {{
      padding: 16px 48px;
      width: 976px;
      max-width: 976px;
      box-sizing: border-box;
      font-family: 'IBM Plex Sans Arabic', Tahoma, Arial, sans-serif;
    }}

    .rows {{
      width: 100%;
      border-collapse: collapse;
    }}
    .rows tr td {{
      padding: 16px 0;
      border-bottom: 1px solid #e5e7eb;
      vertical-align: middle;
    }}
    .rows tr:last-child td {{ border-bottom: 0; }}

    .rows .label {{
      width: 45%;
      color: #6c737f;
      font-size: 12px;
      text-align: right;
      direction: rtl;
    }}
    .rows .val {{
      width: 55%;
      color: #161616;
      font-size: 12px;
      font-weight: 600;
      text-align: left;
    }}

    .ltr {{
      direction: ltr !important;
      unicode-bidi: embed;
      text-align: left;
    }}

    .footer-bg {{
      height: 120px;
      width: 976px;
      max-width: 976px;
      background-repeat: no-repeat;
      background-size: 100% 100%;
      background-image: url('file:///{imagesRootPathUrl}/bg-footer.png');
    }}

    .footer {{
      width: 976px;
      max-width: 976px;
      box-sizing: border-box;
      background: #1f2a37;
      padding: 16px 48px;
      font-family: 'IBM Plex Sans Arabic', Tahoma, Arial, sans-serif;
    }}
    .footer table {{
      width: 100%;
      border-collapse: collapse;
    }}
    .footer td {{
      color: #fff;
      font-weight: 600;
      font-size: 10px;
      padding: 0;
    }}
    .footer .right {{ text-align: right; }}
    .footer .left {{ text-align: left; }}
  </style>

  <title>Speaker Account</title>
</head>

<body>
  <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0"">
    <tr>
      <td align=""center"" style=""padding:24px 12px;"">

        <table role=""presentation"" class=""card"" cellpadding=""0"" cellspacing=""0"" border=""0"">
          <tr>
            <td>

              <!-- HEADER -->
              <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0"" class=""header"">
                <tr>
                  <td width=""50%"" align=""right"" valign=""top"">
                    <img src=""file:///{imagesRootPathUrl}/conferences-logo.png"" width=""290"" alt=""Logo""
                         style=""display:block;border:0;outline:none;text-decoration:none;width:290px;max-width:100%;height:auto;"" />
                  </td>
                  <td width=""50%"" align=""left"" valign=""top"">
                    <img src=""file:///{imagesRootPathUrl}/saudi-vision-2030-logo-svg-1.png"" width=""96"" alt=""Vision 2030""
                         style=""display:block;border:0;outline:none;text-decoration:none;width:96px;max-width:100%;height:auto;"" />
                  </td>
                </tr>

                <tr>
                  <td colspan=""2"" class=""title"">
                    {Enc(speaker.FullNameAr)}
                  </td>
                </tr>

                <tr>
                  <td colspan=""2"" class=""subtitle"">
                    حساب متحدثين
                  </td>
                </tr>

                <tr>
                  <td colspan=""2"" class=""subtitle"">
                    <span class=""muted"">رقم بطاقة الأحوال | الاقامة | الرقم الوطني :</span>
                    <span class=""value ltr"">{Enc(speaker.SSN)}</span>
                  </td>
                </tr>

                <tr>
                  <td class=""subtitle"">
                    <span class=""muted"">تاريخ الميلاد :</span>
                    <span class=""value ltr"">{speaker.BirthDate:yyyy-MM-dd}</span>
                  </td>
                  <td class=""subtitle"" style=""text-align:left;"">
                    <span class=""muted"">تاريخ التسجيل :</span>
                    <span class=""value ltr"">{speaker.CreationDate:yyyy-MM-dd}</span>
                  </td>
                </tr>
              </table>

              <!-- DETAILS -->
              <div class=""section"">
                <table class=""rows"" role=""presentation"" cellpadding=""0"" cellspacing=""0"" border=""0"">

                  <tr>
                    <td class=""label"">الجنسية :</td>
                    <td class=""val"">{Enc(speaker.Nationality?.LookupEn)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">الجنس :</td>
                    <td class=""val"">{Enc(speaker.Gender?.LookupEn)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">رقم الجوال :</td>
                    <td class=""val ltr"">{Enc(speaker.Phone)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">البريد الالكتروني :</td>
                    <td class=""val ltr"">{Enc(speaker.Email)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">المنطقة :</td>
                    <td class=""val"">{Enc(speaker.Region?.LookupEn)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">المدينة :</td>
                    <td class=""val"">{Enc(speaker.City?.LookupEn)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">بلد الإقامة :</td>
                    <td class=""val"">{Enc(speaker.ResidenceCountry?.LookupEn)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">رمز الدولة :</td>
                    <td class=""val ltr"">+966</td>
                  </tr>

                  <tr>
                    <td class=""label"">المستوى التعليمي :</td>
                    <td class=""val"">{Enc(speaker.EducationLevel?.LookupEn)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">التخصص :</td>
                    <td class=""val"">{Enc(speaker.Speciality)}</td>
                  </tr>

                </table>
              </div>

              <!-- FOOTER BG -->
              <div class=""footer-bg""></div>

              <!-- FOOTER BAR -->
              <div class=""footer"">
                <table role=""presentation"" cellpadding=""0"" cellspacing=""0"" border=""0"">
                  <tr>
                    <td class=""right"">تاريخ اصدار المستند :</td>
                    <td class=""left ltr"">12/12/2024</td>
                  </tr>
                </table>
              </div>

            </td>
          </tr>
        </table>

      </td>
    </tr>
  </table>
</body>
</html>";
    }
}
