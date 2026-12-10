using System.Text.Encodings.Web;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using Microsoft.AspNetCore.Hosting;
using static core.Enum.Enum;

namespace services.Templates.AccountsTemplates.Accounts.CapabilitiesHeadquarter;

public class CapabilitiesHeadquarterEnHtmlTemplate : IAccountHtmlTemplateGenerator
{
    private readonly ICapabilitiesHeadquarterRepository _repository;
    private readonly IWebHostEnvironment _env;

    public CapabilitiesHeadquarterEnHtmlTemplate(ICapabilitiesHeadquarterRepository repository, IWebHostEnvironment env)
    {
        _repository = repository;
        _env = env;
    }

    public core.Enum.Enum.EntityTypesEnum AccountType => EntityTypesEnum.CapabilitiesHeadquarter;

    public core.Enum.Enum.TemplateLanguage Language => TemplateLanguage.En;

    public async Task<string> GenerateAsync(int accountId)
    {
        var imagesRootPath = Path.Combine(_env.WebRootPath, "Images");
        var imagesRootPathUrl = imagesRootPath.Replace("\\", "/");

        var model = (
            await _repository.GetWithIncludesAndConditionAsync(
                x => x.FkLinkedAccountId == accountId,
                x => x.Ownership,
                x => x.Type,
                x => x.Category,
                x => x.LinkedAccount,
                x => x.SubCategory,
                x => x.City
            )
        ).FirstOrDefault();

        model ??= new();

        string Enc(string? v) => HtmlEncoder.Default.Encode(v ?? string.Empty);

        return $@"
<!doctype html>
<html lang=""en"" dir=""ltr"" xmlns=""http://www.w3.org/1999/xhtml"">
<head>
  <meta charset=""utf-8"" />
  <meta name=""viewport"" content=""width=device-width,initial-scale=1"" />
  <meta name=""x-apple-disable-message-reformatting"" />
  {AccountTemplateFonts.FontFaces(_env.WebRootPath)}

  <style>
    html, body {{ direction: ltr; }}
    body {{
      margin: 0;
      padding: 0;
      background: #fff;
      font-family: 'IBM Plex Sans Arabic', Arial, sans-serif;
      text-align: left;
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
      text-align: left;
    }}
    .rows .val {{
      width: 55%;
      color: #161616;
      font-size: 12px;
      font-weight: 600;
      text-align: right;
    }}

    /* Numbers/emails/dates - keep them stable */
    .ltr {{
      direction: ltr !important;
      unicode-bidi: embed;
    }}

    .footer-bg {{
      height: 90px;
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
      font-family: 'IBM Plex Sans Arabic', Arial, sans-serif;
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
    .footer .left {{ text-align: left; }}
    .footer .right {{ text-align: right; }}
  </style>

  <title>Hosting Headquarters Account</title>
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
                  <td width=""50%"" align=""left"" valign=""top"">
                    <img src=""file:///{imagesRootPathUrl}/conferences-logo.png"" width=""290"" alt=""Logo""
                         style=""display:block;border:0;outline:none;text-decoration:none;width:290px;max-width:100%;height:auto;"" />
                  </td>
                  <td width=""50%"" align=""right"" valign=""top"">
                    <img src=""file:///{imagesRootPathUrl}/saudi-vision-2030-logo-svg-1.png"" width=""96"" alt=""Vision 2030""
                         style=""display:block;border:0;outline:none;text-decoration:none;width:96px;max-width:100%;height:auto;"" />
                  </td>
                </tr>

                <tr>
                  <td colspan=""2"" class=""title"">
                    {Enc(model.NameEn)}
                  </td>
                </tr>

                <tr>
                  <td colspan=""2"" class=""subtitle"">
                    Hosting Headquarters Account
                  </td>
                </tr>

                <tr>
                  <td colspan=""2"" class=""subtitle"">
                    <span class=""muted"">Unified Establishment Number :</span>
                    <span class=""value ltr"">{Enc(model.UnionNumber)}</span>
                  </td>
                </tr>

                <tr>
                  <td class=""subtitle"">
                    <span class=""muted"">Type of Business Activity :</span>
                    <span class=""value"">{Enc(model.CommercialActivityType)}</span>
                  </td>
                  <td class=""subtitle"" style=""text-align:right;"">
                    <span class=""muted"">Registration Date :</span>
                    <span class=""value ltr"">{model.CreationDate:yyyy-MM-dd}</span>
                  </td>
                </tr>
              </table>

              <!-- DETAILS -->
              <div class=""section"">
                <table class=""rows"" role=""presentation"" cellpadding=""0"" cellspacing=""0"" border=""0"">
                  <tr>
                    <td class=""label"">Establishment Ownership :</td>
                    <td class=""val"">{Enc(model.Ownership?.Name)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Executive Director Name :</td>
                    <td class=""val"">{Enc(model.CEONameEn)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Source of Commercial Registration :</td>
                    <td class=""val"">{Enc(model.SourceOfCommercialLicense)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Commercial Registration Start Date :</td>
                    <td class=""val ltr"">{model.IssueDate:yyyy-MM-dd}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Commercial Registration Expiry Date :</td>
                    <td class=""val ltr"">{model.DueDate:yyyy-MM-dd}</td>
                  </tr>

                  <tr>
                    <td class=""label"">ID Number :</td>
                    <td class=""val ltr"">{Enc(model.SSN)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Company Trade Name :</td>
                    <td class=""val"">{Enc(model.PromotionalName)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Hosting Headquarters Type :</td>
                    <td class=""val"">{Enc(model.Type?.Name)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Establishment Classification :</td>
                    <td class=""val"">{Enc(model.Category?.Name)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Subcategory :</td>
                    <td class=""val"">{Enc(model.SubCategory?.NameEn)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Account Manager Name :</td>
                    <td class=""val"">{Enc(model.LinkedAccount?.Name)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Account Manager Phone :</td>
                    <td class=""val ltr"">{Enc(model.LinkedAccount?.PhoneNumber)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Account Manager Email :</td>
                    <td class=""val ltr"">{Enc(model.LinkedAccount?.Email)}</td>
                  </tr>
                </table>
              </div>

              <!-- FOOTER BG -->
              <div class=""footer-bg""></div>

              <!-- FOOTER BAR -->
              <div class=""footer"">
                <table role=""presentation"" cellpadding=""0"" cellspacing=""0"" border=""0"">
                  <tr>
                    <td class=""left"">Document Issue Date :</td>
                    <td class=""right ltr"">{DateTime.Now:dd/MM/yyyy}</td>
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
