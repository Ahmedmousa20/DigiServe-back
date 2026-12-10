using System.Text.Encodings.Web;
using infra.Repository.Modules.Accounts.Comapanies;
using Microsoft.AspNetCore.Hosting;
using static core.Enum.Enum;

namespace services.Templates.AccountsTemplates.Accounts.Companies;

public class CompaniesEnHtmlTemplate : IAccountHtmlTemplateGenerator
{
    private readonly ICompanyRepository _repository;
    private readonly IWebHostEnvironment _env;

    public CompaniesEnHtmlTemplate(ICompanyRepository repository, IWebHostEnvironment env)
    {
        _repository = repository;
        _env = env;
    }

    public core.Enum.Enum.EntityTypesEnum AccountType => EntityTypesEnum.Company;

    public core.Enum.Enum.TemplateLanguage Language => TemplateLanguage.En;

    public Task<string> GenerateAsync(int accountId) => GenerateAsync(accountId, AccountType);

    public async Task<string> GenerateAsync(int accountId, EntityTypesEnum entityType)
    {
        var imagesRootPath = Path.Combine(_env.WebRootPath, "Images");
        var imagesRootPathUrl = imagesRootPath.Replace("\\", "/");

        var company = (
            await _repository.GetWithIncludesAndConditionAsync(x => x.LinkedAccountId == accountId, x => x.CreationUser)
        ).FirstOrDefault();

        company ??= new();

        var accountTypeName =
            entityType == EntityTypesEnum.OrganizingEntitiesAndCompanies
                ? "Entities - companies and institutions"
                : "Private Sector Companies and Establishments Account";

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
      font-family: 'IBM Plex Sans Arabic', Arial, sans-serif;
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

    /* Keep numbers/emails/dates stable */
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

  <title>Company Account</title>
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
                    {Enc(company.Name)}
                  </td>
                </tr>

                <tr>
                  <td colspan=""2"" class=""subtitle"">
                    {accountTypeName}
                  </td>
                </tr>

                <tr>
                  <td colspan=""2"" class=""subtitle"">
                    <span class=""muted"">Unified Establishment Number :</span>
                    <span class=""value ltr"">{Enc(company.UnionNumber)}</span>
                  </td>
                </tr>

                <tr>
                  <td class=""subtitle"">
                    <span class=""muted"">Type of Business Activity :</span>
                    <span class=""value"">{Enc(company.ActivityCommercialType)}</span>
                  </td>
                  <td class=""subtitle"" style=""text-align:right;"">
                    <span class=""muted"">Registration Date :</span>
                    <span class=""value ltr"">{company.CreationDate:yyyy-MM-dd}</span>
                  </td>
                </tr>
              </table>

              <!-- DETAILS -->
              <div class=""section"">
                <table class=""rows"" role=""presentation"" cellpadding=""0"" cellspacing=""0"" border=""0"">

                  <tr>
                    <td class=""label"">Source of the Commercial Registration :</td>
                    <td class=""val"">{Enc(company.SourceCommercialName)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Commercial Registration Start Date :</td>
                    <td class=""val ltr"">{company.StartLicanceDate:dd/MM/yyyy}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Commercial Registration Expiry Date :</td>
                    <td class=""val ltr"">12/12/2025</td>
                  </tr>

                  <tr>
                    <td class=""label"">Type of Company / Establishment :</td>
                    <td class=""val"">{Enc(company.CompanyType)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Registered Owner / Executive Director Name :</td>
                    <td class=""val"">{Enc(company.OwnerName)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">ID Number :</td>
                    <td class=""val ltr"">{Enc(company.SSN)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Entity Email Address :</td>
                    <td class=""val ltr"">{Enc(company.Email)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Company Trade Name :</td>
                    <td class=""val"">{Enc(company.PublicName)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Baladi License Number :</td>
                    <td class=""val ltr"">{Enc(company.LicanceCountryNumber)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Account Manager Name :</td>
                    <td class=""val"">{Enc(company.CreationUser?.FullNameEn)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Account Manager Phone :</td>
                    <td class=""val ltr"">{Enc(company.CreationUser?.PhoneNumber)}</td>
                  </tr>

                  <tr>
                    <td class=""label"">Account Manager Email :</td>
                    <td class=""val ltr"">{Enc(company.CreationUser?.Email)}</td>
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
                    <td class=""right ltr"">12/12/2024</td>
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
